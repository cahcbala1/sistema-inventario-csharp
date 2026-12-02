namespace Inventario.Presentacion.Formularios;

partial class FrmReporteMovimientos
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
        lblMes = new Label();
        cboMes = new ComboBox();
        lblAnio = new Label();
        nudAnio = new NumericUpDown();
        lblCategoria = new Label();
        cboCategoria = new ComboBox();
        btnGenerar = new Button();
        btnVistaPrevia = new Button();
        btnImprimir = new Button();
        lblTitulo = new Label();
        dgvReporte = new DataGridView();
        lblTotales = new Label();
        lblNota = new Label();
        btnCerrar = new Button();
        printDocument = new System.Drawing.Printing.PrintDocument();
        printPreviewDialog = new PrintPreviewDialog();
        printDialog = new PrintDialog();
        ((System.ComponentModel.ISupportInitialize)nudAnio).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
        SuspendLayout();
        //
        // lblMes
        //
        lblMes.AutoSize = true;
        lblMes.Location = new Point(12, 18);
        lblMes.Name = "lblMes";
        lblMes.Text = "Mes:";
        //
        // cboMes
        //
        cboMes.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMes.Location = new Point(50, 15);
        cboMes.Name = "cboMes";
        cboMes.Size = new Size(130, 23);
        cboMes.TabIndex = 0;
        //
        // lblAnio
        //
        lblAnio.AutoSize = true;
        lblAnio.Location = new Point(195, 18);
        lblAnio.Name = "lblAnio";
        lblAnio.Text = "Año:";
        //
        // nudAnio
        //
        nudAnio.Location = new Point(232, 15);
        nudAnio.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
        nudAnio.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
        nudAnio.Name = "nudAnio";
        nudAnio.Size = new Size(70, 23);
        nudAnio.TabIndex = 1;
        nudAnio.Value = new decimal(new int[] { 2026, 0, 0, 0 });
        //
        // lblCategoria
        //
        lblCategoria.AutoSize = true;
        lblCategoria.Location = new Point(318, 18);
        lblCategoria.Name = "lblCategoria";
        lblCategoria.Text = "Categoría:";
        //
        // cboCategoria
        //
        cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategoria.Location = new Point(386, 15);
        cboCategoria.Name = "cboCategoria";
        cboCategoria.Size = new Size(200, 23);
        cboCategoria.TabIndex = 2;
        //
        // btnGenerar
        //
        btnGenerar.Location = new Point(600, 12);
        btnGenerar.Name = "btnGenerar";
        btnGenerar.Size = new Size(94, 29);
        btnGenerar.TabIndex = 3;
        btnGenerar.Text = "&Generar";
        btnGenerar.UseVisualStyleBackColor = true;
        btnGenerar.Click += btnGenerar_Click;
        //
        // btnVistaPrevia
        //
        btnVistaPrevia.Location = new Point(700, 12);
        btnVistaPrevia.Name = "btnVistaPrevia";
        btnVistaPrevia.Size = new Size(110, 29);
        btnVistaPrevia.TabIndex = 4;
        btnVistaPrevia.Text = "&Vista previa";
        btnVistaPrevia.UseVisualStyleBackColor = true;
        btnVistaPrevia.Click += btnVistaPrevia_Click;
        //
        // btnImprimir
        //
        btnImprimir.Location = new Point(816, 12);
        btnImprimir.Name = "btnImprimir";
        btnImprimir.Size = new Size(94, 29);
        btnImprimir.TabIndex = 5;
        btnImprimir.Text = "&Imprimir";
        btnImprimir.UseVisualStyleBackColor = true;
        btnImprimir.Click += btnImprimir_Click;
        //
        // lblTitulo
        //
        lblTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
        lblTitulo.Location = new Point(12, 50);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(936, 28);
        lblTitulo.Text = "Reporte de movimientos del mes";
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
        //
        // dgvReporte
        //
        dgvReporte.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvReporte.Location = new Point(12, 82);
        dgvReporte.Name = "dgvReporte";
        dgvReporte.Size = new Size(936, 430);
        dgvReporte.TabIndex = 6;
        //
        // lblTotales
        //
        lblTotales.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblTotales.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        lblTotales.Location = new Point(12, 520);
        lblTotales.Name = "lblTotales";
        lblTotales.Size = new Size(936, 24);
        lblTotales.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblNota
        //
        lblNota.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblNota.AutoSize = true;
        lblNota.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic);
        lblNota.ForeColor = Color.DimGray;
        lblNota.Location = new Point(12, 566);
        lblNota.Name = "lblNota";
        lblNota.Text = "Saldo final = Saldo inicial + Entradas - Salidas.  No se incluyen movimientos anulados.";
        //
        // btnCerrar
        //
        btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCerrar.Location = new Point(854, 558);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(94, 30);
        btnCerrar.TabIndex = 7;
        btnCerrar.Text = "&Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click += btnCerrar_Click;
        //
        // printDocument
        //
        printDocument.DocumentName = "Reporte de movimientos";
        printDocument.BeginPrint += printDocument_BeginPrint;
        printDocument.PrintPage += printDocument_PrintPage;
        //
        // printPreviewDialog
        //
        printPreviewDialog.ClientSize = new Size(1000, 700);
        printPreviewDialog.Document = printDocument;
        printPreviewDialog.Name = "printPreviewDialog";
        printPreviewDialog.Text = "Vista previa del reporte";
        printPreviewDialog.UseAntiAlias = true;
        //
        // printDialog
        //
        printDialog.Document = printDocument;
        printDialog.UseEXDialog = true;
        //
        // FrmReporteMovimientos
        //
        AcceptButton = btnGenerar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(960, 600);
        Controls.Add(lblMes);
        Controls.Add(cboMes);
        Controls.Add(lblAnio);
        Controls.Add(nudAnio);
        Controls.Add(lblCategoria);
        Controls.Add(cboCategoria);
        Controls.Add(btnGenerar);
        Controls.Add(btnVistaPrevia);
        Controls.Add(btnImprimir);
        Controls.Add(lblTitulo);
        Controls.Add(dgvReporte);
        Controls.Add(lblTotales);
        Controls.Add(lblNota);
        Controls.Add(btnCerrar);
        MinimumSize = new Size(976, 500);
        Name = "FrmReporteMovimientos";
        Text = "Reporte de Movimientos del Mes";
        Load += FrmReporteMovimientos_Load;
        ((System.ComponentModel.ISupportInitialize)nudAnio).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblMes;
    private ComboBox cboMes;
    private Label lblAnio;
    private NumericUpDown nudAnio;
    private Label lblCategoria;
    private ComboBox cboCategoria;
    private Button btnGenerar;
    private Button btnVistaPrevia;
    private Button btnImprimir;
    private Label lblTitulo;
    private DataGridView dgvReporte;
    private Label lblTotales;
    private Label lblNota;
    private Button btnCerrar;
    private System.Drawing.Printing.PrintDocument printDocument;
    private PrintPreviewDialog printPreviewDialog;
    private PrintDialog printDialog;
}
