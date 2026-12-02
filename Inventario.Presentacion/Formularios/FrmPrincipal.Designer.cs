namespace Inventario.Presentacion.Formularios;

partial class FrmPrincipal
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Código generado por el Diseñador de Windows Forms

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        menuPrincipal = new MenuStrip();
        mnuSistema = new ToolStripMenuItem();
        mnuSalir = new ToolStripMenuItem();
        mnuCatalogos = new ToolStripMenuItem();
        mnuCategorias = new ToolStripMenuItem();
        mnuProductos = new ToolStripMenuItem();
        mnuTransacciones = new ToolStripMenuItem();
        mnuMovimientos = new ToolStripMenuItem();
        mnuReporte = new ToolStripMenuItem();
        mnuReporteMovimientos = new ToolStripMenuItem();
        mnuVentana = new ToolStripMenuItem();
        mnuCascada = new ToolStripMenuItem();
        mnuMosaico = new ToolStripMenuItem();
        mnuCerrarTodas = new ToolStripMenuItem();
        separadorVentana = new ToolStripSeparator();
        barraEstado = new StatusStrip();
        lblEstado = new ToolStripStatusLabel();
        lblBaseDatos = new ToolStripStatusLabel();
        lblFecha = new ToolStripStatusLabel();
        timerReloj = new System.Windows.Forms.Timer(components);
        menuPrincipal.SuspendLayout();
        barraEstado.SuspendLayout();
        SuspendLayout();
        //
        // menuPrincipal
        //
        menuPrincipal.Items.AddRange(new ToolStripItem[] { mnuSistema, mnuCatalogos, mnuTransacciones, mnuReporte, mnuVentana });
        menuPrincipal.Location = new Point(0, 0);
        menuPrincipal.MdiWindowListItem = mnuVentana;
        menuPrincipal.Name = "menuPrincipal";
        menuPrincipal.Size = new Size(1000, 24);
        menuPrincipal.TabIndex = 0;
        //
        // mnuSistema
        //
        mnuSistema.DropDownItems.AddRange(new ToolStripItem[] { mnuSalir });
        mnuSistema.Name = "mnuSistema";
        mnuSistema.Text = "&Sistema";
        //
        // mnuSalir
        //
        mnuSalir.Name = "mnuSalir";
        mnuSalir.ShortcutKeys = Keys.Alt | Keys.F4;
        mnuSalir.Text = "&Salir";
        mnuSalir.Click += mnuSalir_Click;
        //
        // mnuCatalogos
        //
        mnuCatalogos.DropDownItems.AddRange(new ToolStripItem[] { mnuCategorias, mnuProductos });
        mnuCatalogos.Name = "mnuCatalogos";
        mnuCatalogos.Text = "&Catálogos";
        //
        // mnuCategorias
        //
        mnuCategorias.Name = "mnuCategorias";
        mnuCategorias.ShortcutKeys = Keys.Control | Keys.D1;
        mnuCategorias.Text = "&Categorías";
        mnuCategorias.Click += mnuCategorias_Click;
        //
        // mnuProductos
        //
        mnuProductos.Name = "mnuProductos";
        mnuProductos.ShortcutKeys = Keys.Control | Keys.D2;
        mnuProductos.Text = "&Productos";
        mnuProductos.Click += mnuProductos_Click;
        //
        // mnuTransacciones
        //
        mnuTransacciones.DropDownItems.AddRange(new ToolStripItem[] { mnuMovimientos });
        mnuTransacciones.Name = "mnuTransacciones";
        mnuTransacciones.Text = "&Transacciones";
        //
        // mnuMovimientos
        //
        mnuMovimientos.Name = "mnuMovimientos";
        mnuMovimientos.ShortcutKeys = Keys.Control | Keys.M;
        mnuMovimientos.Text = "&Registro de movimientos";
        mnuMovimientos.Click += mnuMovimientos_Click;
        //
        // mnuReporte
        //
        mnuReporte.DropDownItems.AddRange(new ToolStripItem[] { mnuReporteMovimientos });
        mnuReporte.Name = "mnuReporte";
        mnuReporte.Text = "&Reporte";
        //
        // mnuReporteMovimientos
        //
        mnuReporteMovimientos.Name = "mnuReporteMovimientos";
        mnuReporteMovimientos.ShortcutKeys = Keys.Control | Keys.R;
        mnuReporteMovimientos.Text = "&Movimientos del mes";
        mnuReporteMovimientos.Click += mnuReporteMovimientos_Click;
        //
        // mnuVentana
        //
        mnuVentana.DropDownItems.AddRange(new ToolStripItem[] { mnuCascada, mnuMosaico, mnuCerrarTodas, separadorVentana });
        mnuVentana.Name = "mnuVentana";
        mnuVentana.Text = "&Ventana";
        //
        // mnuCascada
        //
        mnuCascada.Name = "mnuCascada";
        mnuCascada.Text = "&Cascada";
        mnuCascada.Click += mnuCascada_Click;
        //
        // mnuMosaico
        //
        mnuMosaico.Name = "mnuMosaico";
        mnuMosaico.Text = "&Mosaico horizontal";
        mnuMosaico.Click += mnuMosaico_Click;
        //
        // mnuCerrarTodas
        //
        mnuCerrarTodas.Name = "mnuCerrarTodas";
        mnuCerrarTodas.Text = "Cerrar &todas";
        mnuCerrarTodas.Click += mnuCerrarTodas_Click;
        //
        // barraEstado
        //
        barraEstado.Items.AddRange(new ToolStripItem[] { lblEstado, lblBaseDatos, lblFecha });
        barraEstado.Location = new Point(0, 628);
        barraEstado.Name = "barraEstado";
        barraEstado.Size = new Size(1000, 22);
        barraEstado.TabIndex = 1;
        //
        // lblEstado
        //
        lblEstado.Name = "lblEstado";
        lblEstado.Spring = true;
        lblEstado.Text = "Listo";
        lblEstado.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblBaseDatos
        //
        lblBaseDatos.BorderSides = ToolStripStatusLabelBorderSides.Left;
        lblBaseDatos.Name = "lblBaseDatos";
        lblBaseDatos.Text = "Base de datos";
        //
        // lblFecha
        //
        lblFecha.BorderSides = ToolStripStatusLabelBorderSides.Left;
        lblFecha.Name = "lblFecha";
        lblFecha.Text = "Fecha";
        //
        // timerReloj
        //
        timerReloj.Enabled = true;
        timerReloj.Interval = 1000;
        timerReloj.Tick += timerReloj_Tick;
        //
        // FrmPrincipal
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 650);
        Controls.Add(barraEstado);
        Controls.Add(menuPrincipal);
        IsMdiContainer = true;
        MainMenuStrip = menuPrincipal;
        MinimumSize = new Size(800, 500);
        Name = "FrmPrincipal";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Principal - Sistema de Inventario";
        WindowState = FormWindowState.Maximized;
        FormClosing += FrmPrincipal_FormClosing;
        Load += FrmPrincipal_Load;
        menuPrincipal.ResumeLayout(false);
        menuPrincipal.PerformLayout();
        barraEstado.ResumeLayout(false);
        barraEstado.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuPrincipal;
    private ToolStripMenuItem mnuSistema;
    private ToolStripMenuItem mnuSalir;
    private ToolStripMenuItem mnuCatalogos;
    private ToolStripMenuItem mnuCategorias;
    private ToolStripMenuItem mnuProductos;
    private ToolStripMenuItem mnuTransacciones;
    private ToolStripMenuItem mnuMovimientos;
    private ToolStripMenuItem mnuReporte;
    private ToolStripMenuItem mnuReporteMovimientos;
    private ToolStripMenuItem mnuVentana;
    private ToolStripMenuItem mnuCascada;
    private ToolStripMenuItem mnuMosaico;
    private ToolStripMenuItem mnuCerrarTodas;
    private ToolStripSeparator separadorVentana;
    private StatusStrip barraEstado;
    private ToolStripStatusLabel lblEstado;
    private ToolStripStatusLabel lblBaseDatos;
    private ToolStripStatusLabel lblFecha;
    private System.Windows.Forms.Timer timerReloj;
}
