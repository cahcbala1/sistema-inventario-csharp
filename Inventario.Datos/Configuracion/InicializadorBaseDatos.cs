using System.Reflection;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Inventario.Datos.Configuracion;

/// <summary>
/// Crea la base de datos y sus tablas la primera vez que se ejecuta el sistema,
/// usando el script InventarioDB.sql incrustado en el ensamblado.
/// </summary>
public static class InicializadorBaseDatos
{
    public static void AsegurarBaseDatos()
    {
        using var conexion = new SqlConnection(Conexion.CadenaMaster);
        conexion.Open();

        foreach (var lote in DividirEnLotes(LeerScript()))
        {
            using var comando = new SqlCommand(lote, conexion) { CommandTimeout = 120 };
            comando.ExecuteNonQuery();
        }
    }

    private static string LeerScript()
    {
        var ensamblado = Assembly.GetExecutingAssembly();
        var recurso = ensamblado.GetManifestResourceNames()
            .First(n => n.EndsWith("InventarioDB.sql", StringComparison.OrdinalIgnoreCase));

        using var stream = ensamblado.GetManifestResourceStream(recurso)!;
        using var lector = new StreamReader(stream, Encoding.UTF8);
        return lector.ReadToEnd();
    }

    /// <summary>Separa el script en lotes usando la palabra GO (como lo hace SSMS).</summary>
    private static IEnumerable<string> DividirEnLotes(string script)
    {
        var lote = new StringBuilder();
        foreach (var linea in script.Split('\n'))
        {
            if (linea.Trim().Equals("GO", StringComparison.OrdinalIgnoreCase))
            {
                if (lote.ToString().Trim().Length > 0) yield return lote.ToString();
                lote.Clear();
            }
            else
            {
                lote.AppendLine(linea.TrimEnd('\r'));
            }
        }
        if (lote.ToString().Trim().Length > 0) yield return lote.ToString();
    }
}
