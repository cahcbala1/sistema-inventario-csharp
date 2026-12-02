using Inventario.Datos.Configuracion;
using Inventario.Presentacion.Utilidades;

namespace Inventario.Presentacion.Formularios;

/// <summary>
/// Formulario MDI principal con los menús Sistema, Catálogos, Transacciones y Reporte.
/// </summary>
public partial class FrmPrincipal : Form
{
    public FrmPrincipal()
    {
        InitializeComponent();
    }

    private void FrmPrincipal_Load(object? sender, EventArgs e)
    {
        lblBaseDatos.Text = $"BD: {Conexion.NombreBaseDatos} en {Conexion.Servidor}";
        ActualizarReloj();
    }

    /// <summary>
    /// Abre un formulario hijo dentro del MDI. Si ya está abierto, lo activa en lugar de crear otro.
    /// </summary>
    private void AbrirFormulario<T>() where T : Form, new()
    {
        var existente = MdiChildren.OfType<T>().FirstOrDefault();
        if (existente is not null)
        {
            if (existente.WindowState == FormWindowState.Minimized)
                existente.WindowState = FormWindowState.Normal;
            existente.Activate();
            return;
        }

        var formulario = new T { MdiParent = this };
        formulario.Show();

        // Si el formulario no cabe en el área disponible, se maximiza dentro del MDI.
        var areaMdi = Controls.OfType<MdiClient>().First().ClientSize;
        if (formulario.Width > areaMdi.Width || formulario.Height > areaMdi.Height)
            formulario.WindowState = FormWindowState.Maximized;

        lblEstado.Text = $"Abierto: {formulario.Text}";
    }

    // ----------------------------- Sistema
    private void mnuSalir_Click(object? sender, EventArgs e) => Close();

    private void FrmPrincipal_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing &&
            !Mensajes.Confirmar("¿Desea salir del Sistema de Inventario?"))
        {
            e.Cancel = true;
        }
    }

    // ----------------------------- Catálogos
    private void mnuCategorias_Click(object? sender, EventArgs e) => AbrirFormulario<FrmCategorias>();
    private void mnuProductos_Click(object? sender, EventArgs e) => AbrirFormulario<FrmProductos>();

    // ----------------------------- Transacciones
    private void mnuMovimientos_Click(object? sender, EventArgs e) => AbrirFormulario<FrmMovimiento>();

    // ----------------------------- Reporte
    private void mnuReporteMovimientos_Click(object? sender, EventArgs e) => AbrirFormulario<FrmReporteMovimientos>();

    // ----------------------------- Ventana
    private void mnuCascada_Click(object? sender, EventArgs e) => LayoutMdi(MdiLayout.Cascade);
    private void mnuMosaico_Click(object? sender, EventArgs e) => LayoutMdi(MdiLayout.TileHorizontal);

    private void mnuCerrarTodas_Click(object? sender, EventArgs e)
    {
        foreach (var hijo in MdiChildren) hijo.Close();
        lblEstado.Text = "Listo";
    }

    private void timerReloj_Tick(object? sender, EventArgs e) => ActualizarReloj();

    private void ActualizarReloj() => lblFecha.Text = DateTime.Now.ToString("dddd dd/MM/yyyy  hh:mm:ss tt");
}
