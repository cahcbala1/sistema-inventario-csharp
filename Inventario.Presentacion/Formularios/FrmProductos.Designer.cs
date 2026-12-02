namespace Inventario.Presentacion.Formularios;

partial class FrmProductos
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
        lblCodigo = new Label();
        txtCodigo = new TextBox();
        chkActivo = new CheckBox();
        lblNombre = new Label();
        txtNombre = new TextBox();
        lblCategoria = new Label();
        cboCategoria = new ComboBox();
        lblUnidad = new Label();
        cboUnidad = new ComboBox();
        lblPrecioCosto = new Label();
        nudPrecioCosto = new NumericUpDown();
        lblPrecioVenta = new Label();
        nudPrecioVenta = new NumericUpDown();
        lblStockMinimo = new Label();
        nudStockMinimo = new NumericUpDown();
        lblStock = new Label();
        txtStock = new TextBox();
        lblNotaStock = new Label();
        btnNuevo = new Button();
        btnGuardar = new Button();
        btnEliminar = new Button();
        btnCancelar = new Button();
        btnCerrar = new Button();
        lblBuscar = new Label();
        txtBuscar = new TextBox();
        lblTotal = new Label();
        dgvProductos = new DataGridView();
        errorProvider = new ErrorProvider(components);
        grpDatos.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudPrecioCosto).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudPrecioVenta).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudStockMinimo).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        //
        // grpDatos
        //
        grpDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpDatos.Controls.Add(lblId);
        grpDatos.Controls.Add(txtId);
        grpDatos.Controls.Add(lblCodigo);
        grpDatos.Controls.Add(txtCodigo);
        grpDatos.Controls.Add(chkActivo);
        grpDatos.Controls.Add(lblNombre);
        grpDatos.Controls.Add(txtNombre);
        grpDatos.Controls.Add(lblCategoria);
        grpDatos.Controls.Add(cboCategoria);
        grpDatos.Controls.Add(lblUnidad);
        grpDatos.Controls.Add(cboUnidad);
        grpDatos.Controls.Add(lblPrecioCosto);
        grpDatos.Controls.Add(nudPrecioCosto);
        grpDatos.Controls.Add(lblPrecioVenta);
        grpDatos.Controls.Add(nudPrecioVenta);
        grpDatos.Controls.Add(lblStockMinimo);
        grpDatos.Controls.Add(nudStockMinimo);
        grpDatos.Controls.Add(lblStock);
        grpDatos.Controls.Add(txtStock);
        grpDatos.Controls.Add(lblNotaStock);
        grpDatos.Location = new Point(12, 12);
        grpDatos.Name = "grpDatos";
        grpDatos.Size = new Size(876, 160);
        grpDatos.TabIndex = 0;
        grpDatos.TabStop = false;
        grpDatos.Text = "Datos del producto";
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
        txtId.Size = new Size(100, 23);
        txtId.TabStop = false;
        //
        // lblCodigo
        //
        lblCodigo.AutoSize = true;
        lblCodigo.Location = new Point(235, 30);
        lblCodigo.Name = "lblCodigo";
        lblCodigo.Text = "Código: *";
        //
        // txtCodigo
        //
        txtCodigo.CharacterCasing = CharacterCasing.Upper;
        txtCodigo.Location = new Point(320, 27);
        txtCodigo.MaxLength = 20;
        txtCodigo.Name = "txtCodigo";
        txtCodigo.Size = new Size(140, 23);
        txtCodigo.TabIndex = 1;
        //
        // chkActivo
        //
        chkActivo.AutoSize = true;
        chkActivo.Checked = true;
        chkActivo.CheckState = CheckState.Checked;
        chkActivo.Location = new Point(490, 29);
        chkActivo.Name = "chkActivo";
        chkActivo.TabIndex = 2;
        chkActivo.Text = "Activo";
        chkActivo.UseVisualStyleBackColor = true;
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
        txtNombre.MaxLength = 100;
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(350, 23);
        txtNombre.TabIndex = 3;
        //
        // lblCategoria
        //
        lblCategoria.AutoSize = true;
        lblCategoria.Location = new Point(490, 61);
        lblCategoria.Name = "lblCategoria";
        lblCategoria.Text = "Categoría: *";
        //
        // cboCategoria
        //
        cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategoria.Location = new Point(580, 58);
        cboCategoria.Name = "cboCategoria";
        cboCategoria.Size = new Size(270, 23);
        cboCategoria.TabIndex = 4;
        //
        // lblUnidad
        //
        lblUnidad.AutoSize = true;
        lblUnidad.Location = new Point(15, 92);
        lblUnidad.Name = "lblUnidad";
        lblUnidad.Text = "Unidad:";
        //
        // cboUnidad
        //
        cboUnidad.Items.AddRange(new object[] { "UND", "CAJA", "BOLSA", "PAQUETE", "KG", "LB", "LT", "GALON" });
        cboUnidad.Location = new Point(110, 89);
        cboUnidad.MaxLength = 20;
        cboUnidad.Name = "cboUnidad";
        cboUnidad.Size = new Size(100, 23);
        cboUnidad.TabIndex = 5;
        //
        // lblPrecioCosto
        //
        lblPrecioCosto.AutoSize = true;
        lblPrecioCosto.Location = new Point(235, 92);
        lblPrecioCosto.Name = "lblPrecioCosto";
        lblPrecioCosto.Text = "Precio costo:";
        //
        // nudPrecioCosto
        //
        nudPrecioCosto.DecimalPlaces = 2;
        nudPrecioCosto.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
        nudPrecioCosto.Location = new Point(320, 89);
        nudPrecioCosto.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
        nudPrecioCosto.Name = "nudPrecioCosto";
        nudPrecioCosto.Size = new Size(140, 23);
        nudPrecioCosto.TabIndex = 6;
        nudPrecioCosto.TextAlign = HorizontalAlignment.Right;
        nudPrecioCosto.ThousandsSeparator = true;
        //
        // lblPrecioVenta
        //
        lblPrecioVenta.AutoSize = true;
        lblPrecioVenta.Location = new Point(490, 92);
        lblPrecioVenta.Name = "lblPrecioVenta";
        lblPrecioVenta.Text = "Precio venta:";
        //
        // nudPrecioVenta
        //
        nudPrecioVenta.DecimalPlaces = 2;
        nudPrecioVenta.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
        nudPrecioVenta.Location = new Point(580, 89);
        nudPrecioVenta.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
        nudPrecioVenta.Name = "nudPrecioVenta";
        nudPrecioVenta.Size = new Size(140, 23);
        nudPrecioVenta.TabIndex = 7;
        nudPrecioVenta.TextAlign = HorizontalAlignment.Right;
        nudPrecioVenta.ThousandsSeparator = true;
        //
        // lblStockMinimo
        //
        lblStockMinimo.AutoSize = true;
        lblStockMinimo.Location = new Point(15, 123);
        lblStockMinimo.Name = "lblStockMinimo";
        lblStockMinimo.Text = "Stock mínimo:";
        //
        // nudStockMinimo
        //
        nudStockMinimo.Location = new Point(110, 120);
        nudStockMinimo.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        nudStockMinimo.Name = "nudStockMinimo";
        nudStockMinimo.Size = new Size(100, 23);
        nudStockMinimo.TabIndex = 8;
        nudStockMinimo.TextAlign = HorizontalAlignment.Right;
        //
        // lblStock
        //
        lblStock.AutoSize = true;
        lblStock.Location = new Point(235, 123);
        lblStock.Name = "lblStock";
        lblStock.Text = "Existencia:";
        //
        // txtStock
        //
        txtStock.Location = new Point(320, 120);
        txtStock.Name = "txtStock";
        txtStock.ReadOnly = true;
        txtStock.Size = new Size(140, 23);
        txtStock.TabStop = false;
        txtStock.TextAlign = HorizontalAlignment.Right;
        //
        // lblNotaStock
        //
        lblNotaStock.AutoSize = true;
        lblNotaStock.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic);
        lblNotaStock.ForeColor = Color.DimGray;
        lblNotaStock.Location = new Point(490, 124);
        lblNotaStock.Name = "lblNotaStock";
        lblNotaStock.Text = "La existencia solo cambia mediante movimientos de inventario.";
        //
        // btnNuevo
        //
        btnNuevo.Location = new Point(12, 182);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(94, 30);
        btnNuevo.TabIndex = 1;
        btnNuevo.Text = "&Nuevo";
        btnNuevo.UseVisualStyleBackColor = true;
        btnNuevo.Click += btnNuevo_Click;
        //
        // btnGuardar
        //
        btnGuardar.Location = new Point(112, 182);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(94, 30);
        btnGuardar.TabIndex = 2;
        btnGuardar.Text = "&Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += btnGuardar_Click;
        //
        // btnEliminar
        //
        btnEliminar.Location = new Point(212, 182);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(94, 30);
        btnEliminar.TabIndex = 3;
        btnEliminar.Text = "&Eliminar";
        btnEliminar.UseVisualStyleBackColor = true;
        btnEliminar.Click += btnEliminar_Click;
        //
        // btnCancelar
        //
        btnCancelar.Location = new Point(312, 182);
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
        btnCerrar.Location = new Point(794, 182);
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
        lblBuscar.Location = new Point(12, 229);
        lblBuscar.Name = "lblBuscar";
        lblBuscar.Text = "Buscar:";
        //
        // txtBuscar
        //
        txtBuscar.Location = new Point(70, 226);
        txtBuscar.Name = "txtBuscar";
        txtBuscar.PlaceholderText = "Código, nombre o categoría";
        txtBuscar.Size = new Size(336, 23);
        txtBuscar.TabIndex = 6;
        txtBuscar.TextChanged += txtBuscar_TextChanged;
        //
        // lblTotal
        //
        lblTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTotal.Location = new Point(440, 229);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(448, 15);
        lblTotal.Text = "0 registros";
        lblTotal.TextAlign = ContentAlignment.MiddleRight;
        //
        // dgvProductos
        //
        dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvProductos.Location = new Point(12, 257);
        dgvProductos.Name = "dgvProductos";
        dgvProductos.Size = new Size(876, 311);
        dgvProductos.TabIndex = 7;
        dgvProductos.DataBindingComplete += dgvProductos_DataBindingComplete;
        dgvProductos.SelectionChanged += dgvProductos_SelectionChanged;
        //
        // errorProvider
        //
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        //
        // FrmProductos
        //
        AcceptButton = btnGuardar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 580);
        Controls.Add(grpDatos);
        Controls.Add(btnNuevo);
        Controls.Add(btnGuardar);
        Controls.Add(btnEliminar);
        Controls.Add(btnCancelar);
        Controls.Add(btnCerrar);
        Controls.Add(lblBuscar);
        Controls.Add(txtBuscar);
        Controls.Add(lblTotal);
        Controls.Add(dgvProductos);
        MinimumSize = new Size(916, 480);
        Name = "FrmProductos";
        Text = "Catálogo de Productos";
        Activated += FrmProductos_Activated;
        Load += FrmProductos_Load;
        grpDatos.ResumeLayout(false);
        grpDatos.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudPrecioCosto).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudPrecioVenta).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudStockMinimo).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private GroupBox grpDatos;
    private Label lblId;
    private TextBox txtId;
    private Label lblCodigo;
    private TextBox txtCodigo;
    private CheckBox chkActivo;
    private Label lblNombre;
    private TextBox txtNombre;
    private Label lblCategoria;
    private ComboBox cboCategoria;
    private Label lblUnidad;
    private ComboBox cboUnidad;
    private Label lblPrecioCosto;
    private NumericUpDown nudPrecioCosto;
    private Label lblPrecioVenta;
    private NumericUpDown nudPrecioVenta;
    private Label lblStockMinimo;
    private NumericUpDown nudStockMinimo;
    private Label lblStock;
    private TextBox txtStock;
    private Label lblNotaStock;
    private Button btnNuevo;
    private Button btnGuardar;
    private Button btnEliminar;
    private Button btnCancelar;
    private Button btnCerrar;
    private Label lblBuscar;
    private TextBox txtBuscar;
    private Label lblTotal;
    private DataGridView dgvProductos;
    private ErrorProvider errorProvider;
}
