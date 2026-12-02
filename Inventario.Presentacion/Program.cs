using System.Globalization;
using Inventario.Datos.Configuracion;
using Inventario.Presentacion.Formularios;
using Inventario.Presentacion.Utilidades;

namespace Inventario.Presentacion;

internal static class Program
{
    /// <summary>
    /// Punto de entrada principal de la aplicación.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        // Formato de Panamá: moneda B/. y punto decimal.
        var cultura = new CultureInfo("es-PA");
        CultureInfo.DefaultThreadCurrentCulture = cultura;
        CultureInfo.DefaultThreadCurrentUICulture = cultura;

        ApplicationConfiguration.Initialize();
        Application.ThreadException += (_, e) => Mensajes.Error(e.Exception);

        try
        {
            // Crea la base de datos y las tablas si todavía no existen.
            InicializadorBaseDatos.AsegurarBaseDatos();
        }
        catch (Exception ex)
        {
            Mensajes.Error("No fue posible conectar o crear la base de datos en " +
                           $"{Conexion.Servidor}.\n\nDetalle: {ex.Message}");
            return;
        }

        Application.Run(new FrmPrincipal());
    }
}
