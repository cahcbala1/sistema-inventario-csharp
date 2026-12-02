namespace Inventario.Presentacion.Formularios;

partial class FrmCategorias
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
        grpDatos = new GroupBox();
        lblId = new Label();
        txtId = new TextBox();
        lblNombre = new Label();
        txtNombre = new TextBox();
        chkActivo = new CheckBox();
        lblDescripcion = new Label();
        txtDescripcion = new TextBox();
        btnNuevo = new Button();
        btnGuardar = new Button();
        btnEliminar = new Button();
        btnCancelar = new Button();
        btnCerrar = new Button();
        lblBuscar = new Label();
        txtBuscar = new TextBox();
        lblTotal = new Label();
        dgvCategorias = new DataGridView();
        errorProvider = new ErrorProvider(components);
        grpDatos.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCategorias).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        //
        // grpDatos
        //
        grpDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpDatos.Controls.Add(lblId);
        grpDatos.Controls.Add(txtId);
        grpDatos.Controls.Add(lblNombre);
        grpDatos.Controls.Add(txtNombre);
        grpDatos.Controls.Add(chkActivo);
        grpDatos.Controls.Add(lblDescripcion);
        grpDatos.Controls.Add(txtDescripcion);
        grpDatos.Location = new Point(12, 12);
        grpDatos.Name = "grpDatos";
        grpDatos.Size = new Size(756, 128);
        grpDatos.TabIndex = 0;
        grpDatos.TabStop = false;
        grpDatos.Text = "Datos de la categoría";
        //
        // lblId
        //
        lblId.AutoSize = true;
        lblId.Location = new Point(15, 30);
        lblId.Name = "lblId";
        lblId.Text = "ID:";
        //
        // txtId
        //
        txtId.Location = new Point(110, 27);
        txtId.Name = "txtId";
        txtId.ReadOnly = true;
        txtId.Size = new Size(80, 23);
        txtId.TabStop = false;
        //
        // lblNombre
        //
        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(15, 61);
        lblNombre.Name = "lblNombre";
        lblNombre.Text = "Nombre: *";
        //
        // txtNombre
        //
        txtNombre.Location = new Point(110, 58);
        txtNombre.MaxLength = 60;
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(300, 23);
        txtNombre.TabIndex = 1;
        //
        // chkActivo
        //
        chkActivo.AutoSize = true;
        chkActivo.Checked = true;
        chkActivo.CheckState = CheckState.Checked;
        chkActivo.Location = new Point(440, 60);
        chkActivo.Name = "chkActivo";
        chkActivo.TabIndex = 2;
        chkActivo.Text = "Activa";
        chkActivo.UseVisualStyleBackColor = true;
        //
        // lblDescripcion
        //
        lblDescripcion.AutoSize = true;
        lblDescripcion.Location = new Point(15, 92);
        lblDescripcion.Name = "lblDescripcion";
        lblDescripcion.Text = "Descripción:";
        //
        // txtDescripcion
        //
        txtDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtDescripcion.Location = new Point(110, 89);
        txtDescripcion.MaxLength = 200;
        txtDescripcion.Name = "txtDescripcion";
        txtDescripcion.Size = new Size(625, 23);
        txtDescripcion.TabIndex = 3;
        //
        // btnNuevo
        //
        btnNuevo.Location = new Point(12, 150);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(94, 30);
        btnNuevo.TabIndex = 1;
        btnNuevo.Text = "&Nuevo";
        btnNuevo.UseVisualStyleBackColor = true;
        btnNuevo.Click += btnNuevo_Click;
        //
        // btnGuardar
        //
        btnGuardar.Location = new Point(112, 150);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(94, 30);
        btnGuardar.TabIndex = 2;
        btnGuardar.Text = "&Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += btnGuardar_Click;
        //
        // btnEliminar
        //
        btnEliminar.Location = new Point(212, 150);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(94, 30);
        btnEliminar.TabIndex = 3;
        btnEliminar.Text = "&Eliminar";
        btnEliminar.UseVisualStyleBackColor = true;
        btnEliminar.Click += btnEliminar_Click;
        //
        // btnCancelar
        //
        btnCancelar.Location = new Point(312, 150);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(94, 30);
        btnCancelar.TabIndex = 4;
        btnCancelar.Text = "Ca&ncelar";
        btnCancelar.UseVisualStyleBackColor = true;
        btnCancelar.Click += btnCancelar_Click;
        //
        // btnCerrar
        //
        btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCerrar.Location = new Point(674, 150);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(94, 30);
        btnCerrar.TabIndex = 5;
        btnCerrar.Text = "&Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click += btnCerrar_Click;
        //
        // lblBuscar
        //
        lblBuscar.AutoSize = true;
        lblBuscar.Location = new Point(12, 197);
        lblBuscar.Name = "lblBuscar";
        lblBuscar.Text = "Buscar:";
        //
        // txtBuscar
        //
        txtBuscar.Location = new Point(70, 194);
        txtBuscar.Name = "txtBuscar";
        txtBuscar.PlaceholderText = "Escriba para filtrar por nombre o descripción";
        txtBuscar.Size = new Size(336, 23);
        txtBuscar.TabIndex = 6;
        txtBuscar.TextChanged += txtBuscar_TextChanged;
        //
        // lblTotal
        //
        lblTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTotal.Location = new Point(520, 197);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(248, 15);
        lblTotal.Text = "0 registros";
        lblTotal.TextAlign = ContentAlignment.MiddleRight;
        //
        // dgvCategorias
        //
        dgvCategorias.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvCategorias.Location = new Point(12, 225);
        dgvCategorias.Name = "dgvCategorias";
        dgvCategorias.Size = new Size(756, 283);
        dgvCategorias.TabIndex = 7;
        dgvCategorias.SelectionChanged += dgvCategorias_SelectionChanged;
        //
        // errorProvider
        //
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        //
        // FrmCategorias
        //
        AcceptButton = btnGuardar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(780, 520);
        Controls.Add(grpDatos);
        Controls.Add(btnNuevo);
        Controls.Add(btnGuardar);
        Controls.Add(btnEliminar);
        Controls.Add(btnCancelar);
        Controls.Add(btnCerrar);
        Controls.Add(lblBuscar);
        Controls.Add(txtBuscar);
        Controls.Add(lblTotal);
        Controls.Add(dgvCategorias);
        MinimumSize = new Size(700, 450);
        Name = "FrmCategorias";
        Text = "Catálogo de Categorías";
        Load += FrmCategorias_Load;
        grpDatos.ResumeLayout(false);
        grpDatos.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCategorias).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private GroupBox grpDatos;
    private Label lblId;
    private TextBox txtId;
    private Label lblNombre;
    private TextBox txtNombre;
    private CheckBox chkActivo;
    private Label lblDescripcion;
    private TextBox txtDescripcion;
    private Button btnNuevo;
    private Button btnGuardar;
    private Button btnEliminar;
    private Button btnCancelar;
    private Button btnCerrar;
    private Label lblBuscar;
    private TextBox txtBuscar;
    private Label lblTotal;
    private DataGridView dgvCategorias;
    private ErrorProvider errorProvider;
}
