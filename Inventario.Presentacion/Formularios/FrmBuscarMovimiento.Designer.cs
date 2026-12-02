namespace Inventario.Presentacion.Formularios;

partial class FrmBuscarMovimiento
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
        lblDesde = new Label();
        dtpDesde = new DateTimePicker();
        lblHasta = new Label();
        dtpHasta = new DateTimePicker();
        lblTipo = new Label();
        cboTipo = new ComboBox();
        btnBuscar = new Button();
        dgvMovimientos = new DataGridView();
        lblResumen = new Label();
        btnSeleccionar = new Button();
        btnCancelar = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvMovimientos).BeginInit();
        SuspendLayout();
        //
        // lblDesde
        //
        lblDesde.AutoSize = true;
        lblDesde.Location = new Point(12, 18);
        lblDesde.Name = "lblDesde";
        lblDesde.Text = "Desde:";
        //
        // dtpDesde
        //
        dtpDesde.Format = DateTimePickerFormat.Short;
        dtpDesde.Location = new Point(60, 15);
        dtpDesde.Name = "dtpDesde";
        dtpDesde.Size = new Size(115, 23);
        dtpDesde.TabIndex = 0;
        //
        // lblHasta
        //
        lblHasta.AutoSize = true;
        lblHasta.Location = new Point(190, 18);
        lblHasta.Name = "lblHasta";
        lblHasta.Text = "Hasta:";
        //
        // dtpHasta
        //
        dtpHasta.Format = DateTimePickerFormat.Short;
        dtpHasta.Location = new Point(235, 15);
        dtpHasta.Name = "dtpHasta";
        dtpHasta.Size = new Size(115, 23);
        dtpHasta.TabIndex = 1;
        //
        // lblTipo
        //
        lblTipo.AutoSize = true;
        lblTipo.Location = new Point(368, 18);
        lblTipo.Name = "lblTipo";
        lblTipo.Text = "Tipo:";
        //
        // cboTipo
        //
        cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTipo.Location = new Point(405, 15);
        cboTipo.Name = "cboTipo";
        cboTipo.Size = new Size(160, 23);
        cboTipo.TabIndex = 2;
        //
        // btnBuscar
        //
        btnBuscar.Location = new Point(580, 12);
        btnBuscar.Name = "btnBuscar";
        btnBuscar.Size = new Size(94, 29);
        btnBuscar.TabIndex = 3;
        btnBuscar.Text = "&Buscar";
        btnBuscar.UseVisualStyleBackColor = true;
        btnBuscar.Click += btnBuscar_Click;
        //
        // dgvMovimientos
        //
        dgvMovimientos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvMovimientos.Location = new Point(12, 52);
        dgvMovimientos.Name = "dgvMovimientos";
        dgvMovimientos.Size = new Size(836, 360);
        dgvMovimientos.TabIndex = 4;
        dgvMovimientos.CellDoubleClick += dgvMovimientos_CellDoubleClick;
        dgvMovimientos.DataBindingComplete += dgvMovimientos_DataBindingComplete;
        dgvMovimientos.KeyDown += dgvMovimientos_KeyDown;
        //
        // lblResumen
        //
        lblResumen.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblResumen.AutoSize = true;
        lblResumen.ForeColor = Color.DimGray;
        lblResumen.Location = new Point(12, 429);
        lblResumen.Name = "lblResumen";
        lblResumen.Text = "0 movimiento(s)";
        //
        // btnSeleccionar
        //
        btnSeleccionar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSeleccionar.Location = new Point(654, 422);
        btnSeleccionar.Name = "btnSeleccionar";
        btnSeleccionar.Size = new Size(94, 30);
        btnSeleccionar.TabIndex = 5;
        btnSeleccionar.Text = "&Seleccionar";
        btnSeleccionar.UseVisualStyleBackColor = true;
        btnSeleccionar.Click += btnSeleccionar_Click;
        //
        // btnCancelar
        //
        btnCancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancelar.DialogResult = DialogResult.Cancel;
        btnCancelar.Location = new Point(754, 422);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(94, 30);
        btnCancelar.TabIndex = 6;
        btnCancelar.Text = "Ca&ncelar";
        btnCancelar.UseVisualStyleBackColor = true;
        //
        // FrmBuscarMovimiento
        //
        AcceptButton = btnBuscar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancelar;
        ClientSize = new Size(860, 464);
        Controls.Add(lblDesde);
        Controls.Add(dtpDesde);
        Controls.Add(lblHasta);
        Controls.Add(dtpHasta);
        Controls.Add(lblTipo);
        Controls.Add(cboTipo);
        Controls.Add(btnBuscar);
        Controls.Add(dgvMovimientos);
        Controls.Add(lblResumen);
        Controls.Add(btnSeleccionar);
        Controls.Add(btnCancelar);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(760, 400);
        Name = "FrmBuscarMovimiento";
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Buscar movimiento";
        Load += FrmBuscarMovimiento_Load;
        ((System.ComponentModel.ISupportInitialize)dgvMovimientos).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblDesde;
    private DateTimePicker dtpDesde;
    private Label lblHasta;
    private DateTimePicker dtpHasta;
    private Label lblTipo;
    private ComboBox cboTipo;
    private Button btnBuscar;
    private DataGridView dgvMovimientos;
    private Label lblResumen;
    private Button btnSeleccionar;
    private Button btnCancelar;
}
