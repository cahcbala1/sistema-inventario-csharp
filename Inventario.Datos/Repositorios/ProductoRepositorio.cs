using System.Data;
using Inventario.Datos.Configuracion;
using Inventario.Datos.Entidades;
using Inventario.Datos.Repositorios.Interfaces;
using Microsoft.Data.SqlClient;

namespace Inventario.Datos.Repositorios;

/// <summary>
/// Acceso a datos de la tabla Producto mediante ADO.NET.
/// </summary>
public class ProductoRepositorio : IProductoRepositorio
{
    private const string SelectBase = """
        SELECT p.ProductoId, p.Codigo, p.Nombre, p.CategoriaId, p.UnidadMedida,
               p.PrecioCosto, p.PrecioVenta, p.StockMinimo, p.Stock, p.Activo, c.Nombre AS Categoria
          FROM dbo.Producto p
         INNER JOIN dbo.Categoria c ON c.CategoriaId = p.CategoriaId
        """;

    public List<Producto> ObtenerTodos() =>
        Consultar($"{SelectBase} ORDER BY p.Codigo");

    public List<Producto> ObtenerActivos() =>
        Consultar($"{SelectBase} WHERE p.Activo = 1 ORDER BY p.Nombre");

    public List<Producto> Buscar(string texto) =>
        Consultar($"{SelectBase} WHERE p.Codigo LIKE @texto OR p.Nombre LIKE @texto OR c.Nombre LIKE @texto ORDER BY p.Codigo",
            new SqlParameter("@texto", $"%{texto.Trim()}%"));

    public Producto? ObtenerPorId(int id) =>
        Consultar($"{SelectBase} WHERE p.ProductoId = @id", new SqlParameter("@id", id)).FirstOrDefault();

    public int Insertar(Producto entidad)
    {
        // El stock inicia en 0: solo los movimientos modifican la existencia.
        const string sql = """
            INSERT INTO dbo.Producto (Codigo, Nombre, CategoriaId, UnidadMedida, PrecioCosto, PrecioVenta, StockMinimo, Stock, Activo)
            OUTPUT INSERTED.ProductoId
            VALUES (@Codigo, @Nombre, @CategoriaId, @UnidadMedida, @PrecioCosto, @PrecioVenta, @StockMinimo, 0, @Activo)
            """;
        try
        {
            using var cn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand(sql, cn);
            AgregarParametros(cmd, entidad);
            cn.Open();
            entidad.ProductoId = (int)cmd.ExecuteScalar()!;
            entidad.Stock = 0;
            return entidad.ProductoId;
        }
        catch (SqlException ex) { throw ErrorDatosException.Desde(ex, "producto"); }
    }

    public void Actualizar(Producto entidad)
    {
        const string sql = """
            UPDATE dbo.Producto
               SET Codigo = @Codigo, Nombre = @Nombre, CategoriaId = @CategoriaId, UnidadMedida = @UnidadMedida,
                   PrecioCosto = @PrecioCosto, PrecioVenta = @PrecioVenta, StockMinimo = @StockMinimo, Activo = @Activo
             WHERE ProductoId = @ProductoId
            """;
        try
        {
            using var cn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand(sql, cn);
            AgregarParametros(cmd, entidad);
            cmd.Parameters.AddWithValue("@ProductoId", entidad.ProductoId);
            cn.Open();
            if (cmd.ExecuteNonQuery() == 0)
                throw new ErrorDatosException("El producto ya no existe.");
        }
        catch (SqlException ex) { throw ErrorDatosException.Desde(ex, "producto"); }
    }

    public void Eliminar(int id)
    {
        try
        {
            using var cn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("DELETE FROM dbo.Producto WHERE ProductoId = @id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            cn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (SqlException ex) { throw ErrorDatosException.Desde(ex, "producto"); }
    }

    private static void AgregarParametros(SqlCommand cmd, Producto p)
    {
        cmd.Parameters.AddWithValue("@Codigo", p.Codigo.Trim().ToUpperInvariant());
        cmd.Parameters.AddWithValue("@Nombre", p.Nombre.Trim());
        cmd.Parameters.AddWithValue("@CategoriaId", p.CategoriaId);
        cmd.Parameters.AddWithValue("@UnidadMedida", p.UnidadMedida.Trim().ToUpperInvariant());
        cmd.Parameters.Add("@PrecioCosto", SqlDbType.Decimal).Value = p.PrecioCosto;
        cmd.Parameters.Add("@PrecioVenta", SqlDbType.Decimal).Value = p.PrecioVenta;
        cmd.Parameters.AddWithValue("@StockMinimo", p.StockMinimo);
        cmd.Parameters.AddWithValue("@Activo", p.Activo);
    }

    private static List<Producto> Consultar(string sql, params SqlParameter[] parametros)
    {
        var lista = new List<Producto>();
        try
        {
            using var cn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddRange(parametros);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Producto
                {
                    ProductoId = dr.GetInt32(0),
                    Codigo = dr.GetString(1),
                    Nombre = dr.GetString(2),
                    CategoriaId = dr.GetInt32(3),
                    UnidadMedida = dr.GetString(4),
                    PrecioCosto = dr.GetDecimal(5),
                    PrecioVenta = dr.GetDecimal(6),
                    StockMinimo = dr.GetInt32(7),
                    Stock = dr.GetInt32(8),
                    Activo = dr.GetBoolean(9),
                    CategoriaNombre = dr.GetString(10)
                });
            }
        }
        catch (SqlException ex) { throw ErrorDatosException.Desde(ex, "producto"); }
        return lista;
    }
}
