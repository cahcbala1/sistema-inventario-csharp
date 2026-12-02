namespace Inventario.Presentacion.Formularios;

partial class FrmMovimiento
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
        grpEncabezado = new GroupBox();
        lblNumero = new Label();
        txtNumero = new TextBox();
        lblFecha = new Label();
        dtpFecha = new DateTimePicker();
        lblTipo = new Label();
        cboTipo = new ComboBox();
        lblNaturaleza = new Label();
        lblDocumento = new Label();
        txtDocumento = new TextBox();
        lblTercero = new Label();
        txtTercero = new TextBox();
        lblEstado = new Label();
        lblObservacion = new Label();
        txtObservacion = new TextBox();
        grpDetalle = new GroupBox();
        lblProducto = new Label();
        cboProducto = new ComboBox();
        lblExistencia = new Label();
        lblCantidad = new Label();
        nudCantidad = new NumericUpDown();
        lblPrecio = new Label();
        nudPrecio = new NumericUpDown();
        btnAgregar = new Button();
        dgvDetalle = new DataGridView();
        btnQuitar = new Button();
        lblAyuda = new Label();
        lblTotal = new Label();
        btnNuevo = new Button();
        btnGuardar = new Button();
        btnBuscar = new Button();
        btnAnular = new Button();
        btnCerrar = new Button();
        errorProvider = new ErrorProvider(components);
        grpEncabezado.SuspendLayout();
        grpDetalle.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        //
        // grpEncabezado
        //
        grpEncabezado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpEncabezado.Controls.Add(lblNumero);
        grpEncabezado.Controls.Add(txtNumero);
        grpEncabezado.Controls.Add(lblFecha);
        grpEncabezado.Controls.Add(dtpFecha);
        grpEncabezado.Controls.Add(lblTipo);
        grpEncabezado.Controls.Add(cboTipo);
        grpEncabezado.Controls.Add(lblNaturaleza);
        grpEncabezado.Controls.Add(lblDocumento);
        grpEncabezado.Controls.Add(txtDocumento);
        grpEncabezado.Controls.Add(lblTercero);
        grpEncabezado.Controls.Add(txtTercero);
        grpEncabezado.Controls.Add(lblEstado);
        grpEncabezado.Controls.Add(lblObservacion);
        grpEncabezado.Controls.Add(txtObservacion);
        grpEncabezado.Location = new Point(12, 12);
        grpEncabezado.Name = "grpEncabezado";
        grpEncabezado.Size = new Size(936, 128);
        grpEncabezado.TabIndex = 0;
        grpEncabezado.TabStop = false;
        grpEncabezado.Text = "Encabezado del movimiento";
        //
        // lblNumero
        //
        lblNumero.AutoSize = true;
        lblNumero.Location = new Point(15, 31);
        lblNumero.Name = "lblNumero";
        lblNumero.Text = "No. Movimiento:";
        //
        // txtNumero
        //
        txtNumero.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        txtNumero.Location = new Point(120, 28);
        txtNumero.Name = "txtNumero";
        txtNumero.ReadOnly = true;
        txtNumero.Size = new Size(100, 23);
        txtNumero.TabStop = false;
        txtNumero.TextAlign = HorizontalAlignment.Center;
        //
        // lblFecha
        //
        lblFecha.AutoSize = true;
        lblFecha.Location = new Point(245, 31);
        lblFecha.Name = "lblFecha";
        lblFecha.Text = "Fecha: *";
        //
        // dtpFecha
        //
        dtpFecha.Format = DateTimePickerFormat.Short;
        dtpFecha.Location = new Point(305, 28);
        dtpFecha.Name = "dtpFecha";
        dtpFecha.Size = new Size(125, 23);
        dtpFecha.TabIndex = 1;
        //
        // lblTipo
        //
        lblTipo.AutoSize = true;
        lblTipo.Location = new Point(450, 31);
        lblTipo.Name = "lblTipo";
        lblTipo.Text = "Tipo: *";
        //
        // cboTipo
        //
        cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTipo.Location = new Point(500, 28);
        cboTipo.Name = "cboTipo";
        cboTipo.Size = new Size(170, 23);
        cboTipo.TabIndex = 2;
        cboTipo.SelectedIndexChanged += cboTipo_SelectedIndexChanged;
        //
        // lblNaturaleza
        //
        lblNaturaleza.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblNaturaleza.BorderStyle = BorderStyle.FixedSingle;
        lblNaturaleza.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblNaturaleza.ForeColor = Color.White;
        lblNaturaleza.Location = new Point(695, 26);
        lblNaturaleza.Name = "lblNaturaleza";
        lblNaturaleza.Size = new Size(225, 27);
        lblNaturaleza.Text = "ENTRADA";
        lblNaturaleza.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblDocumento
        //
        lblDocumento.AutoSize = true;
        lblDocumento.Location = new Point(15, 62);
        lblDocumento.Name = "lblDocumento";
        lblDocumento.Text = "Documento:";
        //
        // txtDocumento
        //
        txtDocumento.CharacterCasing = CharacterCasing.Upper;
        txtDocumento.Location = new Point(120, 59);
        txtDocumento.MaxLength = 30;
        txtDocumento.Name = "txtDocumento";
        txtDocumento.PlaceholderText = "Factura, orden, etc.";
        txtDocumento.Size = new Size(180, 23);
        txtDocumento.TabIndex = 3;
        //
        // lblTercero
        //
        lblTercero.AutoSize = true;
        lblTercero.Location = new Point(318, 62);
        lblTercero.Name = "lblTercero";
        lblTercero.Text = "Proveedor:";
        //
        // txtTercero
        //
        txtTercero.Location = new Point(400, 59);
        txtTercero.MaxLength = 100;
        txtTercero.Name = "txtTercero";
        txtTercero.Size = new Size(270, 23);
        txtTercero.TabIndex = 4;
        //
        // lblEstado
        //
        lblEstado.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblEstado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblEstado.ForeColor = Color.Firebrick;
        lblEstado.Location = new Point(695, 57);
        lblEstado.Name = "lblEstado";
        lblEstado.Size = new Size(225, 27);
        lblEstado.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblObservacion
        //
        lblObservacion.AutoSize = true;
        lblObservacion.Location = new Point(15, 93);
        lblObservacion.Name = "lblObservacion";
        lblObservacion.Text = "Observación:";
        //
        // txtObservacion
        //
        txtObservacion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtObservacion.Location = new Point(120, 90);
        txtObservacion.MaxLength = 250;
        txtObservacion.Name = "txtObservacion";
        txtObservacion.Size = new Size(800, 23);
        txtObservacion.TabIndex = 5;
        //
        // grpDetalle
        //
        grpDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpDetalle.Controls.Add(lblProducto);
        grpDetalle.Controls.Add(cboProducto);
        grpDetalle.Controls.Add(lblExistencia);
        grpDetalle.Controls.Add(lblCantidad);
        grpDetalle.Controls.Add(nudCantidad);
        grpDetalle.Controls.Add(lblPrecio);
        grpDetalle.Controls.Add(nudPrecio);
        grpDetalle.Controls.Add(btnAgregar);
        grpDetalle.Controls.Add(dgvDetalle);
        grpDetalle.Controls.Add(btnQuitar);
        grpDetalle.Controls.Add(lblAyuda);
        grpDetalle.Controls.Add(lblTotal);
        grpDetalle.Location = new Point(12, 148);
        grpDetalle.Name = "grpDetalle";
        grpDetalle.Size = new Size(936, 436);
        grpDetalle.TabIndex = 1;
        grpDetalle.TabStop = false;
        grpDetalle.Text = "Detalle del movimiento";
        //
        // lblProducto
        //
        lblProducto.AutoSize = true;
        lblProducto.Location = new Point(15, 31);
        lblProducto.Name = "lblProducto";
        lblProducto.Text = "Producto:";
        //
        // cboProducto
        //
        cboProducto.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        cboProducto.AutoCompleteSource = AutoCompleteSource.ListItems;
        cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;
        cboProducto.Location = new Point(85, 28);
        cboProducto.Name = "cboProducto";
        cboProducto.Size = new Size(320, 23);
        cboProducto.TabIndex = 0;
        cboProducto.SelectedIndexChanged += cboProducto_SelectedIndexChanged;
        //
        // lblExistencia
        //
        lblExistencia.ForeColor = Color.DimGray;
        lblExistencia.Location = new Point(410, 31);
        lblExistencia.Name = "lblExistencia";
        lblExistencia.Size = new Size(135, 15);
        lblExistencia.Text = "Existencia: -";
        //
        // lblCantidad
        //
        lblCantidad.AutoSize = true;
        lblCantidad.Location = new Point(550, 31);
        lblCantidad.Name = "lblCantidad";
        lblCantidad.Text = "Cantidad:";
        //
        // nudCantidad
        //
        nudCantidad.Location = new Point(615, 28);
        nudCantidad.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudCantidad.Name = "nudCantidad";
        nudCantidad.Size = new Size(75, 23);
        nudCantidad.TabIndex = 1;
        nudCantidad.TextAlign = HorizontalAlignment.Right;
        nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // lblPrecio
        //
        lblPrecio.AutoSize = true;
        lblPrecio.Location = new Point(700, 31);
        lblPrecio.Name = "lblPrecio";
        lblPrecio.Text = "Precio:";
        //
        // nudPrecio
        //
        nudPrecio.DecimalPlaces = 2;
        nudPrecio.Location = new Point(748, 28);
        nudPrecio.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
        nudPrecio.Name = "nudPrecio";
        nudPrecio.Size = new Size(90, 23);
        nudPrecio.TabIndex = 2;
        nudPrecio.TextAlign = HorizontalAlignment.Right;
        nudPrecio.ThousandsSeparator = true;
        //
        // btnAgregar
        //
        btnAgregar.Location = new Point(846, 26);
        btnAgregar.Name = "btnAgregar";
        btnAgregar.Size = new Size(75, 27);
        btnAgregar.TabIndex = 3;
        btnAgregar.Text = "&Agregar";
        btnAgregar.UseVisualStyleBackColor = true;
        btnAgregar.Click += btnAgregar_Click;
        //
        // dgvDetalle
        //
        dgvDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvDetalle.Location = new Point(15, 62);
        dgvDetalle.Name = "dgvDetalle";
        dgvDetalle.Size = new Size(906, 320);
        dgvDetalle.TabIndex = 4;
        dgvDetalle.CellDoubleClick += dgvDetalle_CellDoubleClick;
        dgvDetalle.KeyDown += dgvDetalle_KeyDown;
        //
        // btnQuitar
        //
        btnQuitar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnQuitar.Location = new Point(15, 393);
        btnQuitar.Name = "btnQuitar";
        btnQuitar.Size = new Size(110, 30);
        btnQuitar.TabIndex = 5;
        btnQuitar.Text = "&Quitar línea";
        btnQuitar.UseVisualStyleBackColor = true;
        btnQuitar.Click += btnQuitar_Click;
        //
        // lblAyuda
        //
        lblAyuda.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblAyuda.AutoSize = true;
        lblAyuda.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic);
        lblAyuda.ForeColor = Color.DimGray;
        lblAyuda.Location = new Point(135, 401);
        lblAyuda.Name = "lblAyuda";
        lblAyuda.Text = "Doble clic en una línea para modificarla. Supr para quitarla.";
        //
        // lblTotal
        //
        lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        lblTotal.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTotal.ForeColor = Color.FromArgb(31, 78, 121);
        lblTotal.Location = new Point(521, 391);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(400, 32);
        lblTotal.Text = "Total: B/. 0.00";
        lblTotal.TextAlign = ContentAlignment.MiddleRight;
        //
        // btnNuevo
        //
        btnNuevo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnNuevo.Location = new Point(12, 596);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(94, 32);
        btnNuevo.TabIndex = 2;
        btnNuevo.Text = "&Nuevo";
        btnNuevo.UseVisualStyleBackColor = true;
        btnNuevo.Click += btnNuevo_Click;
        //
        // btnGuardar
        //
        btnGuardar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnGuardar.Location = new Point(112, 596);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(94, 32);
        btnGuardar.TabIndex = 3;
        btnGuardar.Text = "&Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += btnGuardar_Click;
        //
        // btnBuscar
        //
        btnBuscar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnBuscar.Location = new Point(212, 596);
        btnBuscar.Name = "btnBuscar";
        btnBuscar.Size = new Size(94, 32);
        btnBuscar.TabIndex = 4;
        btnBuscar.Text = "&Buscar...";
        btnBuscar.UseVisualStyleBackColor = true;
        btnBuscar.Click += btnBuscar_Click;
        //
        // btnAnular
        //
        btnAnular.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAnular.Location = new Point(312, 596);
        btnAnular.Name = "btnAnular";
        btnAnular.Size = new Size(94, 32);
        btnAnular.TabIndex = 5;
        btnAnular.Text = "A&nular";
        btnAnular.UseVisualStyleBackColor = true;
        btnAnular.Click += btnAnular_Click;
        //
        // btnCerrar
        //
        btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCerrar.Location = new Point(854, 596);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(94, 32);
        btnCerrar.TabIndex = 6;
        btnCerrar.Text = "&Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click += btnCerrar_Click;
        //
        // errorProvider
        //
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        //
        // FrmMovimiento
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(960, 640);
        Controls.Add(grpEncabezado);
        Controls.Add(grpDetalle);
        Controls.Add(btnNuevo);
        Controls.Add(btnGuardar);
        Controls.Add(btnBuscar);
        Controls.Add(btnAnular);
        Controls.Add(btnCerrar);
        MinimumSize = new Size(976, 600);
        Name = "FrmMovimiento";
        Text = "Registro de Movimientos de Inventario";
        FormClosing += FrmMovimiento_FormClosing;
        Load += FrmMovimiento_Load;
        grpEncabezado.ResumeLayout(false);
        grpEncabezado.PerformLayout();
        grpDetalle.ResumeLayout(false);
        grpDetalle.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private GroupBox grpEncabezado;
    private Label lblNumero;
    private TextBox txtNumero;
    private Label lblFecha;
    private DateTimePicker dtpFecha;
    private Label lblTipo;
    private ComboBox cboTipo;
    private Label lblNaturaleza;
    private Label lblDocumento;
    private TextBox txtDocumento;
    private Label lblTercero;
    private TextBox txtTercero;
    private Label lblEstado;
    private Label lblObservacion;
    private TextBox txtObservacion;
    private GroupBox grpDetalle;
    private Label lblProducto;
    private ComboBox cboProducto;
    private Label lblExistencia;
    private Label lblCantidad;
    private NumericUpDown nudCantidad;
    private Label lblPrecio;
    private NumericUpDown nudPrecio;
    private Button btnAgregar;
    private DataGridView dgvDetalle;
    private Button btnQuitar;
    private Label lblAyuda;
    private Label lblTotal;
    private Button btnNuevo;
    private Button btnGuardar;
    private Button btnBuscar;
    private Button btnAnular;
    private Button btnCerrar;
    private ErrorProvider errorProvider;
}
