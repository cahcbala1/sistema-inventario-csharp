using Inventario.Datos.Configuracion;
using Inventario.Datos.Entidades;
using Inventario.Datos.Repositorios.Interfaces;
using Microsoft.Data.SqlClient;

namespace Inventario.Datos.Repositorios;

/// <summary>
/// Acceso a datos de la tabla Categoria mediante ADO.NET.
/// </summary>
public class CategoriaRepositorio : ICategoriaRepositorio
{
    private const string SelectBase =
        "SELECT CategoriaId, Nombre, Descripcion, Activo FROM dbo.Categoria";

    public List<Categoria> ObtenerTodos() =>
        Consultar($"{SelectBase} ORDER BY Nombre");

    public List<Categoria> ObtenerActivas() =>
        Consultar($"{SelectBase} WHERE Activo = 1 ORDER BY Nombre");

    public List<Categoria> Buscar(string texto) =>
        Consultar($"{SelectBase} WHERE Nombre LIKE @texto OR Descripcion LIKE @texto ORDER BY Nombre",
            new SqlParameter("@texto", $"%{texto.Trim()}%"));

    public Categoria? ObtenerPorId(int id) =>
        Consultar($"{SelectBase} WHERE CategoriaId = @id", new SqlParameter("@id", id)).FirstOrDefault();

    public int Insertar(Categoria entidad)
    {
        const string sql = """
            INSERT INTO dbo.Categoria (Nombre, Descripcion, Activo)
            OUTPUT INSERTED.CategoriaId
            VALUES (@Nombre, @Descripcion, @Activo)
            """;
        try
        {
            using var cn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand(sql, cn);
            AgregarParametros(cmd, entidad);
            cn.Open();
            entidad.CategoriaId = (int)cmd.ExecuteScalar()!;
            return entidad.CategoriaId;
        }
        catch (SqlException ex) { throw ErrorDatosException.Desde(ex, "categoría"); }
    }

    public void Actualizar(Categoria entidad)
    {
        const string sql = """
            UPDATE dbo.Categoria
               SET Nombre = @Nombre, Descripcion = @Descripcion, Activo = @Activo
             WHERE CategoriaId = @CategoriaId
            """;
        try
        {
            using var cn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand(sql, cn);
            AgregarParametros(cmd, entidad);
            cmd.Parameters.AddWithValue("@CategoriaId", entidad.CategoriaId);
            cn.Open();
            if (cmd.ExecuteNonQuery() == 0)
                throw new ErrorDatosException("La categoría ya no existe.");
        }
        catch (SqlException ex) { throw ErrorDatosException.Desde(ex, "categoría"); }
    }

    public void Eliminar(int id)
    {
        try
        {
            using var cn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("DELETE FROM dbo.Categoria WHERE CategoriaId = @id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            cn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (SqlException ex) { throw ErrorDatosException.Desde(ex, "categoría"); }
    }

    private static void AgregarParametros(SqlCommand cmd, Categoria c)
    {
        cmd.Parameters.AddWithValue("@Nombre", c.Nombre.Trim());
        cmd.Parameters.AddWithValue("@Descripcion",
            string.IsNullOrWhiteSpace(c.Descripcion) ? DBNull.Value : c.Descripcion.Trim());
        cmd.Parameters.AddWithValue("@Activo", c.Activo);
    }

    private static List<Categoria> Consultar(string sql, params SqlParameter[] parametros)
    {
        var lista = new List<Categoria>();
        try
        {
            using var cn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddRange(parametros);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Categoria
                {
                    CategoriaId = dr.GetInt32(0),
                    Nombre = dr.GetString(1),
                    Descripcion = dr.IsDBNull(2) ? null : dr.GetString(2),
                    Activo = dr.GetBoolean(3)
                });
            }
        }
        catch (SqlException ex) { throw ErrorDatosException.Desde(ex, "categoría"); }
        return lista;
    }
}
