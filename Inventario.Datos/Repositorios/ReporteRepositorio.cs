using System.Data;
using Inventario.Datos.Configuracion;
using Inventario.Datos.Entidades;
using Inventario.Datos.Repositorios.Interfaces;
using Microsoft.Data.SqlClient;

namespace Inventario.Datos.Repositorios;

/// <summary>
/// Consultas de reportes del inventario.
/// </summary>
public class ReporteRepositorio : IReporteRepositorio
{
    /// <summary>
    /// Saldo inicial = entradas - salidas anteriores al primer día del mes.
    /// Entradas / Salidas = cantidades movidas dentro del mes.
    /// Saldo final = saldo inicial + entradas - salidas.
    /// Los movimientos anulados no se toman en cuenta.
    /// </summary>
    public List<ReporteMovimientoItem> MovimientosDelMes(int anio, int mes, int? categoriaId = null)
    {
        const string sql = """
            SELECT p.Codigo, p.Nombre, c.Nombre AS Categoria, p.PrecioCosto,
                   SaldoInicial = ISNULL(SUM(CASE WHEN m.Fecha < @inicio
                                                  THEN CASE m.Naturaleza WHEN 'E' THEN d.Cantidad ELSE -d.Cantidad END END), 0),
                   Entradas     = ISNULL(SUM(CASE WHEN m.Fecha >= @inicio AND m.Naturaleza = 'E' THEN d.Cantidad END), 0),
                   Salidas      = ISNULL(SUM(CASE WHEN m.Fecha >= @inicio AND m.Naturaleza = 'S' THEN d.Cantidad END), 0)
              FROM dbo.Producto p
             INNER JOIN dbo.Categoria c ON c.CategoriaId = p.CategoriaId
              LEFT JOIN (dbo.MovimientoDetalle d
                         INNER JOIN dbo.Movimiento m
                                 ON m.MovimientoId = d.MovimientoId
                                AND m.Anulado = 0
                                AND m.Fecha < @fin)
                     ON d.ProductoId = p.ProductoId
             WHERE (@categoriaId IS NULL OR p.CategoriaId = @categoriaId)
             GROUP BY p.Codigo, p.Nombre, c.Nombre, p.PrecioCosto
             ORDER BY c.Nombre, p.Codigo
            """;

        var inicio = new DateTime(anio, mes, 1);
        var lista = new List<ReporteMovimientoItem>();
        try
        {
            using var cn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.Add("@inicio", SqlDbType.Date).Value = inicio;
            cmd.Parameters.Add("@fin", SqlDbType.Date).Value = inicio.AddMonths(1);
            cmd.Parameters.Add("@categoriaId", SqlDbType.Int).Value = (object?)categoriaId ?? DBNull.Value;
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new ReporteMovimientoItem
                {
                    Codigo = dr.GetString(0),
                    Producto = dr.GetString(1),
                    Categoria = dr.GetString(2),
                    CostoUnitario = dr.GetDecimal(3),
                    SaldoInicial = dr.GetInt32(4),
                    Entradas = dr.GetInt32(5),
                    Salidas = dr.GetInt32(6)
                });
            }
        }
        catch (SqlException ex) { throw ErrorDatosException.Desde(ex, "reporte"); }
        return lista;
    }
}
