using Microsoft.Data.SqlClient;

namespace Inventario.Datos.Configuracion;

/// <summary>
/// Centraliza la cadena de conexión a SQL Server (ADO.NET).
/// </summary>
public static class Conexion
{
    public const string NombreBaseDatos = "InventarioDB";

    /// <summary>Servidor de SQL Server. Cambiar aquí si se usa otra instancia.</summary>
    public static string Servidor { get; set; } = @"(localdb)\MSSQLLocalDB";

    public static string CadenaConexion => Construir(NombreBaseDatos);

    /// <summary>Cadena de conexión a la base master (usada para crear la base de datos).</summary>
    internal static string CadenaMaster => Construir("master");

    public static SqlConnection ObtenerConexion() => new(CadenaConexion);

    private static string Construir(string baseDatos) => new SqlConnectionStringBuilder
    {
        DataSource = Servidor,
        InitialCatalog = baseDatos,
        IntegratedSecurity = true,
        TrustServerCertificate = true,
        ConnectTimeout = 30
    }.ConnectionString;
}
