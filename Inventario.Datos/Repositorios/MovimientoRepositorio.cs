using System.Data;
using Inventario.Datos.Configuracion;
using Inventario.Datos.Entidades;
using Inventario.Datos.Repositorios.Interfaces;
using Microsoft.Data.SqlClient;

namespace Inventario.Datos.Repositorios;

/// <summary>
/// Registro de movimientos (encabezado/detalle). Todas las operaciones que afectan
/// el inventario se ejecutan dentro de una transacción de ADO.NET.
/// </summary>
public class MovimientoRepositorio : IMovimientoRepositorio
{
    public int Registrar(Movimiento movimiento)
    {
        Validar(movimiento);
        movimiento.Naturaleza = TipoMovimiento.ObtenerNaturaleza(movimiento.TipoMovimiento);
        movimiento.CalcularTotal();

        using var cn = Conexion.ObtenerConexion();
        cn.Open();
        using var tx = cn.BeginTransaction();
        try
        {
            // 1. Encabezado
            const string sqlEncabezado = """
                INSERT INTO dbo.Movimiento (Fecha, TipoMovimiento, Naturaleza, Documento, Tercero, Observacion, Total)
                OUTPUT INSERTED.MovimientoId, INSERTED.FechaRegistro
                VALUES (@Fecha, @Tipo, @Naturaleza, @Documento, @Tercero, @Observacion, @Total)
                """;
            using (var cmd = new SqlCommand(sqlEncabezado, cn, tx))
            {
                cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = movimiento.Fecha.Date;
                cmd.Parameters.AddWithValue("@Tipo", movimiento.TipoMovimiento);
                cmd.Parameters.Add("@Naturaleza", SqlDbType.Char, 1).Value = movimiento.Naturaleza.ToString();
                cmd.Parameters.AddWithValue("@Documento", ValorONulo(movimiento.Documento));
                cmd.Parameters.AddWithValue("@Tercero", ValorONulo(movimiento.Tercero));
                cmd.Parameters.AddWithValue("@Observacion", ValorONulo(movimiento.Observacion));
                cmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = movimiento.Total;
                using var dr = cmd.ExecuteReader();
                dr.Read();
                movimiento.MovimientoId = dr.GetInt32(0);
                movimiento.FechaRegistro = dr.GetDateTime(1);
            }

            // 2. Detalle y actualización de existencias
            foreach (var detalle in movimiento.Detalles)
            {
                detalle.MovimientoId = movimiento.MovimientoId;
                InsertarDetalle(cn, tx, detalle);
                AplicarStock(cn, tx, detalle, movimiento.Naturaleza, revertir: false);

                // Una compra actualiza el costo del producto con el último precio de compra.
                if (movimiento.TipoMovimiento == TipoMovimiento.Compra)
                    ActualizarCosto(cn, tx, detalle.ProductoId, detalle.PrecioUnitario);
            }

            tx.Commit();
            return movimiento.MovimientoId;
        }
        catch (SqlException ex)
        {
            tx.Rollback();
            throw ErrorDatosException.Desde(ex, "movimiento");
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public void Anular(int movimientoId)
    {
        var movimiento = ObtenerPorId(movimientoId)
            ?? throw new ErrorDatosException("El movimiento no existe.");
        if (movimiento.Anulado)
            throw new ErrorDatosException("El movimiento ya se encuentra anulado.");

        using var cn = Conexion.ObtenerConexion();
        cn.Open();
        using var tx = cn.BeginTransaction();
        try
        {
            foreach (var detalle in movimiento.Detalles)
                AplicarStock(cn, tx, detalle, movimiento.Naturaleza, revertir: true);

            using var cmd = new SqlCommand(
                "UPDATE dbo.Movimiento SET Anulado = 1 WHERE MovimientoId = @id AND Anulado = 0", cn, tx);
            cmd.Parameters.AddWithValue("@id", movimientoId);
            if (cmd.ExecuteNonQuery() == 0)
                throw new ErrorDatosException("El movimiento ya fue anulado por otro usuario.");

            tx.Commit();
        }
        catch (SqlException ex)
        {
            tx.Rollback();
            throw ErrorDatosException.Desde(ex, "movimiento");
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public Movimiento? ObtenerPorId(int movimientoId)
    {
        const string sqlEncabezado = """
            SELECT MovimientoId, Fecha, TipoMovimiento, Naturaleza, Documento, Tercero, Observacion, Total, Anulado, FechaRegistro
              FROM dbo.Movimiento WHERE MovimientoId = @id
            """;
        const string sqlDetalle = """
            SELECT d.MovimientoDetalleId, d.MovimientoId, d.ProductoId, d.Cantidad, d.PrecioUnitario, p.Codigo, p.Nombre
              FROM dbo.MovimientoDetalle d
             INNER JOIN dbo.Producto p ON p.ProductoId = d.ProductoId
             WHERE d.MovimientoId = @id
             ORDER BY d.MovimientoDetalleId
            """;
        try
        {
            using var cn = Conexion.ObtenerConexion();
            cn.Open();

            Movimiento? movimiento;
            using (var cmd = new SqlCommand(sqlEncabezado, cn))
            {
                cmd.Parameters.AddWithValue("@id", movimientoId);
                using var dr = cmd.ExecuteReader();
                movimiento = dr.Read() ? LeerEncabezado(dr) : null;
            }
            if (movimiento is null) return null;

            using (var cmd = new SqlCommand(sqlDetalle, cn))
            {
                cmd.Parameters.AddWithValue("@id", movimientoId);
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    movimiento.Detalles.Add(new MovimientoDetalle
                    {
                        MovimientoDetalleId = dr.GetInt32(0),
                        MovimientoId = dr.GetInt32(1),
                        ProductoId = dr.GetInt32(2),
                        Cantidad = dr.GetInt32(3),
                        PrecioUnitario = dr.GetDecimal(4),
                        ProductoCodigo = dr.GetString(5),
                        ProductoNombre = dr.GetString(6)
                    });
                }
            }
            return movimiento;
        }
        catch (SqlException ex) { throw ErrorDatosException.Desde(ex, "movimiento"); }
    }

    public List<Movimiento> Listar(DateTime desde, DateTime hasta, string? tipo = null)
    {
        const string sql = """
            SELECT MovimientoId, Fecha, TipoMovimiento, Naturaleza, Documento, Tercero, Observacion, Total, Anulado, FechaRegistro
              FROM dbo.Movimiento
             WHERE Fecha BETWEEN @desde AND @hasta
               AND (@tipo IS NULL OR TipoMovimiento = @tipo)
             ORDER BY Fecha DESC, MovimientoId DESC
            """;
        var lista = new List<Movimiento>();
        try
        {
            using var cn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.Add("@desde", SqlDbType.Date).Value = desde.Date;
            cmd.Parameters.Add("@hasta", SqlDbType.Date).Value = hasta.Date;
            cmd.Parameters.Add("@tipo", SqlDbType.NVarChar, 20).Value = (object?)tipo ?? DBNull.Value;
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(LeerEncabezado(dr));
        }
        catch (SqlException ex) { throw ErrorDatosException.Desde(ex, "movimiento"); }
        return lista;
    }

    // ------------------------------------------------------------------ helpers

    private static void Validar(Movimiento m)
    {
        if (!TipoMovimiento.Todos.Contains(m.TipoMovimiento))
            throw new ErrorDatosException("Seleccione un tipo de movimiento válido.");
        if (m.Detalles.Count == 0)
            throw new ErrorDatosException("El movimiento debe tener al menos un producto en el detalle.");
        if (m.Detalles.Any(d => d.Cantidad <= 0))
            throw new ErrorDatosException("Todas las cantidades deben ser mayores que cero.");
        if (m.Detalles.Any(d => d.PrecioUnitario < 0))
            throw new ErrorDatosException("Los precios no pueden ser negativos.");
    }

    private static void InsertarDetalle(SqlConnection cn, SqlTransaction tx, MovimientoDetalle d)
    {
        const string sql = """
            INSERT INTO dbo.MovimientoDetalle (MovimientoId, ProductoId, Cantidad, PrecioUnitario)
            OUTPUT INSERTED.MovimientoDetalleId
            VALUES (@MovimientoId, @ProductoId, @Cantidad, @PrecioUnitario)
            """;
        using var cmd = new SqlCommand(sql, cn, tx);
        cmd.Parameters.AddWithValue("@MovimientoId", d.MovimientoId);
        cmd.Parameters.AddWithValue("@ProductoId", d.ProductoId);
        cmd.Parameters.AddWithValue("@Cantidad", d.Cantidad);
        cmd.Parameters.Add("@PrecioUnitario", SqlDbType.Decimal).Value = d.PrecioUnitario;
        d.MovimientoDetalleId = (int)cmd.ExecuteScalar()!;
    }

    /// <summary>
    /// Suma o resta la cantidad a la existencia. Si es una salida verifica, dentro de la misma
    /// sentencia UPDATE, que haya existencia suficiente para evitar saldos negativos.
    /// </summary>
    private static void AplicarStock(SqlConnection cn, SqlTransaction tx, MovimientoDetalle d, char naturaleza, bool revertir)
    {
        bool suma = (naturaleza == TipoMovimiento.Entrada) != revertir;

        string sql = suma
            ? "UPDATE dbo.Producto SET Stock = Stock + @cantidad WHERE ProductoId = @id"
            : "UPDATE dbo.Producto SET Stock = Stock - @cantidad WHERE ProductoId = @id AND Stock >= @cantidad";

        using var cmd = new SqlCommand(sql, cn, tx);
        cmd.Parameters.AddWithValue("@cantidad", d.Cantidad);
        cmd.Parameters.AddWithValue("@id", d.ProductoId);

        if (cmd.ExecuteNonQuery() == 0)
        {
            string producto = ObtenerNombreProducto(cn, tx, d.ProductoId);
            throw new ErrorDatosException(revertir
                ? $"No se puede anular: la existencia de '{producto}' quedaría negativa."
                : $"Existencia insuficiente de '{producto}' para la cantidad solicitada ({d.Cantidad}).");
        }
    }

    private static void ActualizarCosto(SqlConnection cn, SqlTransaction tx, int productoId, decimal costo)
    {
        using var cmd = new SqlCommand("UPDATE dbo.Producto SET PrecioCosto = @costo WHERE ProductoId = @id", cn, tx);
        cmd.Parameters.Add("@costo", SqlDbType.Decimal).Value = costo;
        cmd.Parameters.AddWithValue("@id", productoId);
        cmd.ExecuteNonQuery();
    }

    private static string ObtenerNombreProducto(SqlConnection cn, SqlTransaction tx, int productoId)
    {
        using var cmd = new SqlCommand("SELECT Codigo + ' - ' + Nombre FROM dbo.Producto WHERE ProductoId = @id", cn, tx);
        cmd.Parameters.AddWithValue("@id", productoId);
        return cmd.ExecuteScalar() as string ?? $"ID {productoId}";
    }

    private static Movimiento LeerEncabezado(SqlDataReader dr) => new()
    {
        MovimientoId = dr.GetInt32(0),
        Fecha = dr.GetDateTime(1),
        TipoMovimiento = dr.GetString(2),
        Naturaleza = dr.GetString(3)[0],
        Documento = dr.IsDBNull(4) ? null : dr.GetString(4),
        Tercero = dr.IsDBNull(5) ? null : dr.GetString(5),
        Observacion = dr.IsDBNull(6) ? null : dr.GetString(6),
        Total = dr.GetDecimal(7),
        Anulado = dr.GetBoolean(8),
        FechaRegistro = dr.GetDateTime(9)
    };

    private static object ValorONulo(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? DBNull.Value : valor.Trim();
}
