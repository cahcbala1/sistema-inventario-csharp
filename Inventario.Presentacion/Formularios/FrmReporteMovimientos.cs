using System.Drawing.Printing;
using System.Globalization;
using Inventario.Datos.Entidades;
using Inventario.Datos.Repositorios;
using Inventario.Datos.Repositorios.Interfaces;
using Inventario.Presentacion.Utilidades;

namespace Inventario.Presentacion.Formularios;

/// <summary>
/// Reporte de movimientos del mes: saldo inicial, entradas, salidas y saldo final por producto.
/// Se muestra en pantalla y se puede imprimir o ver en vista previa.
/// </summary>
public partial class FrmReporteMovimientos : Form
{
    private readonly IReporteRepositorio _reporteRepositorio = new ReporteRepositorio();
    private readonly ICategoriaRepositorio _categoriaRepositorio = new CategoriaRepositorio();

    private List<ReporteMovimientoItem> _datos = [];
    private string _periodo = string.Empty;
    private string _categoria = string.Empty;

    // Estado de la impresión (por páginas)
    private int _filaActual;
    private int _paginaActual;

    /// <summary>Columnas del reporte impreso: encabezado, ancho (centésimas de pulgada) y alineación derecha.</summary>
    private static readonly (string Titulo, int Ancho, bool Derecha)[] ColumnasImpresion =
    [
        ("Código", 75, false), ("Producto", 225, false), ("Categoría", 110, false),
        ("S. Inicial", 80, true), ("Entradas", 80, true), ("Salidas", 80, true),
        ("S. Final", 80, true), ("Costo", 80, true), ("Valor final", 90, true)
    ];

    public FrmReporteMovimientos()
    {
        InitializeComponent();
        ConfigurarGrid();
    }

    private void ConfigurarGrid()
    {
        EstiloGrid.Aplicar(dgvReporte);
        EstiloGrid.Columna(dgvReporte, nameof(ReporteMovimientoItem.Codigo), "Código", 45);
        EstiloGrid.Columna(dgvReporte, nameof(ReporteMovimientoItem.Producto), "Producto", 120);
        EstiloGrid.Columna(dgvReporte, nameof(ReporteMovimientoItem.Categoria), "Categoría", 60);
        EstiloGrid.Columna(dgvReporte, nameof(ReporteMovimientoItem.SaldoInicial), "Saldo inicial", 45, "N0", derecha: true);
        var entradas = EstiloGrid.Columna(dgvReporte, nameof(ReporteMovimientoItem.Entradas), "Entradas", 40, "N0", derecha: true);
        var salidas = EstiloGrid.Columna(dgvReporte, nameof(ReporteMovimientoItem.Salidas), "Salidas", 40, "N0", derecha: true);
        var final = EstiloGrid.Columna(dgvReporte, nameof(ReporteMovimientoItem.SaldoFinal), "Saldo final", 45, "N0", derecha: true);
        EstiloGrid.Columna(dgvReporte, nameof(ReporteMovimientoItem.CostoUnitario), "Costo unit.", 45, "C2", derecha: true);
        EstiloGrid.Columna(dgvReporte, nameof(ReporteMovimientoItem.ValorFinal), "Valor final", 50, "C2", derecha: true);

        entradas.DefaultCellStyle.ForeColor = Color.SeaGreen;
        salidas.DefaultCellStyle.ForeColor = Color.Chocolate;
        final.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
    }

    private void FrmReporteMovimientos_Load(object? sender, EventArgs e)
    {
        var meses = CultureInfo.CurrentCulture.DateTimeFormat.MonthNames
            .Take(12)
            .Select(m => CultureInfo.CurrentCulture.TextInfo.ToTitleCase(m))
            .ToArray();
        cboMes.Items.AddRange(meses);
        cboMes.SelectedIndex = DateTime.Today.Month - 1;
        nudAnio.Value = DateTime.Today.Year;

        try
        {
            var categorias = new List<Categoria> { new() { CategoriaId = 0, Nombre = "(Todas)" } };
            categorias.AddRange(_categoriaRepositorio.ObtenerTodos());
            cboCategoria.DataSource = categorias;
            cboCategoria.DisplayMember = nameof(Categoria.Nombre);
            cboCategoria.ValueMember = nameof(Categoria.CategoriaId);
        }
        catch (Exception ex) { Mensajes.Error(ex); }

        Generar();
    }

    private void Generar()
    {
        int mes = cboMes.SelectedIndex + 1;
        int anio = (int)nudAnio.Value;
        int? categoriaId = cboCategoria.SelectedValue is int id and > 0 ? id : null;

        try
        {
            Cursor = Cursors.WaitCursor;
            _datos = _reporteRepositorio.MovimientosDelMes(anio, mes, categoriaId);
            dgvReporte.DataSource = _datos;

            _periodo = $"{cboMes.Text} {anio}";
            _categoria = categoriaId is null ? "Todas" : cboCategoria.Text;
            lblTitulo.Text = $"Reporte de movimientos del mes — {_periodo}   (Categoría: {_categoria})";

            lblTotales.Text =
                $"Totales:   Saldo inicial {_datos.Sum(d => d.SaldoInicial):N0}   |   " +
                $"Entradas {_datos.Sum(d => d.Entradas):N0}   |   " +
                $"Salidas {_datos.Sum(d => d.Salidas):N0}   |   " +
                $"Saldo final {_datos.Sum(d => d.SaldoFinal):N0}   |   " +
                $"Valor del inventario {_datos.Sum(d => d.ValorFinal):C2}";
        }
        catch (Exception ex) { Mensajes.Error(ex); }
        finally { Cursor = Cursors.Default; }
    }

    private bool HayDatosParaImprimir()
    {
        if (_datos.Count > 0) return true;
        Mensajes.Advertencia("No hay datos para imprimir. Genere primero el reporte.");
        return false;
    }

    private void btnGenerar_Click(object? sender, EventArgs e) => Generar();

    private void btnVistaPrevia_Click(object? sender, EventArgs e)
    {
        if (!HayDatosParaImprimir()) return;
        printDocument.DefaultPageSettings.Landscape = true;
        printPreviewDialog.WindowState = FormWindowState.Maximized;
        printPreviewDialog.ShowDialog(this);
    }

    private void btnImprimir_Click(object? sender, EventArgs e)
    {
        if (!HayDatosParaImprimir()) return;
        printDocument.DefaultPageSettings.Landscape = true;
        if (printDialog.ShowDialog(this) == DialogResult.OK)
        {
            try { printDocument.Print(); }
            catch (Exception ex) { Mensajes.Error("No se pudo imprimir: " + ex.Message); }
        }
    }

    private void btnCerrar_Click(object? sender, EventArgs e) => Close();

    // =============================================================== Impresión

    private void printDocument_BeginPrint(object? sender, PrintEventArgs e)
    {
        _filaActual = 0;
        _paginaActual = 0;
    }

    private void printDocument_PrintPage(object? sender, PrintPageEventArgs e)
    {
        var g = e.Graphics!;
        var margen = e.MarginBounds;
        _paginaActual++;

        using var fuenteTitulo = new Font("Segoe UI", 15F, FontStyle.Bold);
        using var fuenteSubtitulo = new Font("Segoe UI", 10F);
        using var fuenteEncabezado = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        using var fuenteDatos = new Font("Segoe UI", 8.5F);
        using var fuentePie = new Font("Segoe UI", 7.5F, FontStyle.Italic);
        using var brochaEncabezado = new SolidBrush(EstiloGrid.ColorEncabezado);
        using var brochaAlterna = new SolidBrush(EstiloGrid.ColorAlterno);
        using var lapiz = new Pen(Color.Silver, 0.5F);

        float y = margen.Top;
        float x0 = margen.Left;
        float anchoTotal = ColumnasImpresion.Sum(c => c.Ancho);
        float escala = margen.Width / anchoTotal;
        float alturaFila = fuenteDatos.GetHeight(g) + 8;

        // ---- Encabezado del reporte
        g.DrawString("SISTEMA DE INVENTARIO", fuenteTitulo, brochaEncabezado, x0, y);
        y += fuenteTitulo.GetHeight(g);
        g.DrawString("Reporte de movimientos del mes", fuenteSubtitulo, Brushes.Black, x0, y);
        y += fuenteSubtitulo.GetHeight(g) + 2;
        g.DrawString($"Período: {_periodo}        Categoría: {_categoria}", fuenteSubtitulo, Brushes.Black, x0, y);
        string fecha = $"Impreso: {DateTime.Now:dd/MM/yyyy hh:mm tt}";
        var tamFecha = g.MeasureString(fecha, fuenteSubtitulo);
        g.DrawString(fecha, fuenteSubtitulo, Brushes.Black, margen.Right - tamFecha.Width, y);
        y += fuenteSubtitulo.GetHeight(g) + 10;

        // ---- Encabezado de columnas
        DibujarFila(g, ColumnasImpresion.Select(c => c.Titulo).ToArray(), x0, y, escala, alturaFila,
            fuenteEncabezado, Brushes.White, brochaEncabezado, lapiz);
        y += alturaFila;

        // ---- Filas
        float limite = margen.Bottom - alturaFila * 3; // espacio para totales y pie
        while (_filaActual < _datos.Count && y + alturaFila <= limite)
        {
            var d = _datos[_filaActual];
            string[] valores =
            [
                d.Codigo, d.Producto, d.Categoria,
                d.SaldoInicial.ToString("N0"), d.Entradas.ToString("N0"), d.Salidas.ToString("N0"),
                d.SaldoFinal.ToString("N0"), d.CostoUnitario.ToString("C2"), d.ValorFinal.ToString("C2")
            ];
            DibujarFila(g, valores, x0, y, escala, alturaFila, fuenteDatos, Brushes.Black,
                _filaActual % 2 == 1 ? brochaAlterna : null, lapiz);
            y += alturaFila;
            _filaActual++;
        }

        // ---- Totales (solo en la última página)
        e.HasMorePages = _filaActual < _datos.Count;
        if (!e.HasMorePages)
        {
            string[] totales =
            [
                "", "TOTALES", "",
                _datos.Sum(d => d.SaldoInicial).ToString("N0"), _datos.Sum(d => d.Entradas).ToString("N0"),
                _datos.Sum(d => d.Salidas).ToString("N0"), _datos.Sum(d => d.SaldoFinal).ToString("N0"),
                "", _datos.Sum(d => d.ValorFinal).ToString("C2")
            ];
            using var brochaTotales = new SolidBrush(Color.FromArgb(214, 228, 240));
            DibujarFila(g, totales, x0, y, escala, alturaFila, fuenteEncabezado, Brushes.Black, brochaTotales, lapiz);
        }

        // ---- Pie de página
        string pie = $"Saldo final = Saldo inicial + Entradas - Salidas. No incluye movimientos anulados.      Página {_paginaActual}";
        g.DrawString(pie, fuentePie, Brushes.DimGray, x0, margen.Bottom - fuentePie.GetHeight(g));

        if (!e.HasMorePages)
        {
            _filaActual = 0; // permite imprimir de nuevo desde la vista previa
            _paginaActual = 0;
        }
    }

    private static void DibujarFila(Graphics g, string[] valores, float x, float y, float escala, float alto,
        Font fuente, Brush brochaTexto, Brush? fondo, Pen borde)
    {
        for (int i = 0; i < ColumnasImpresion.Length; i++)
        {
            float ancho = ColumnasImpresion[i].Ancho * escala;
            var celda = new RectangleF(x, y, ancho, alto);
            if (fondo is not null) g.FillRectangle(fondo, celda);
            g.DrawRectangle(borde, celda.X, celda.Y, celda.Width, celda.Height);

            using var formato = new StringFormat
            {
                Alignment = ColumnasImpresion[i].Derecha ? StringAlignment.Far : StringAlignment.Near,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };
            var texto = RectangleF.Inflate(celda, -4, 0);
            g.DrawString(valores[i], fuente, brochaTexto, texto, formato);
            x += ancho;
        }
    }
}
