namespace Inventario.Presentacion.Utilidades;

/// <summary>
/// Atajos para mostrar mensajes al usuario con el mismo título y estilo.
/// </summary>
public static class Mensajes
{
    private const string Titulo = "Sistema de Inventario";

    public static void Informacion(string mensaje) =>
        MessageBox.Show(mensaje, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Advertencia(string mensaje) =>
        MessageBox.Show(mensaje, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Error(string mensaje) =>
        MessageBox.Show(mensaje, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static void Error(Exception ex) => Error(ex.Message);

    public static bool Confirmar(string mensaje) =>
        MessageBox.Show(mensaje, Titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;
}
