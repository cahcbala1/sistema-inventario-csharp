using Inventario.Datos.Entidades;
using Inventario.Datos.Repositorios;
using Inventario.Datos.Repositorios.Interfaces;
using Inventario.Presentacion.Utilidades;

namespace Inventario.Presentacion.Formularios;

/// <summary>
/// Diálogo para buscar movimientos registrados por rango de fechas y tipo.
/// </summary>
public partial class FrmBuscarMovimiento : Form
{
    private const string TodosLosTipos = "(Todos)";
    private readonly IMovimientoRepositorio _repositorio = new MovimientoRepositorio();

    /// <summary>ID del movimiento elegido por el usuario.</summary>
    public int? MovimientoIdSeleccionado { get; private set; }

    public FrmBuscarMovimiento()
    {
        InitializeComponent();
        ConfigurarGrid();
    }

    private void ConfigurarGrid()
    {
        EstiloGrid.Aplicar(dgvMovimientos);
        EstiloGrid.Columna(dgvMovimientos, nameof(Movimiento.MovimientoId), "No.", 35, "D6");
        EstiloGrid.Columna(dgvMovimientos, nameof(Movimiento.Fecha), "Fecha", 45, "dd/MM/yyyy");
        EstiloGrid.Columna(dgvMovimientos, nameof(Movimiento.TipoMovimiento), "Tipo", 60);
        EstiloGrid.Columna(dgvMovimientos, nameof(Movimiento.NaturalezaTexto), "E/S", 35);
        EstiloGrid.Columna(dgvMovimientos, nameof(Movimiento.Documento), "Documento", 55);
        EstiloGrid.Columna(dgvMovimientos, nameof(Movimiento.Tercero), "Proveedor / Cliente", 100);
        EstiloGrid.Columna(dgvMovimientos, nameof(Movimiento.Total), "Total", 50, "C2", derecha: true);
        EstiloGrid.Columna(dgvMovimientos, nameof(Movimiento.Estado), "Estado", 40);
    }

    private void FrmBuscarMovimiento_Load(object? sender, EventArgs e)
    {
        cboTipo.Items.Add(TodosLosTipos);
        cboTipo.Items.AddRange(TipoMovimiento.Todos.Cast<object>().ToArray());
        cboTipo.SelectedIndex = 0;

        var hoy = DateTime.Today;
        dtpDesde.Value = new DateTime(hoy.Year, hoy.Month, 1).AddMonths(-2);
        dtpHasta.Value = hoy;
        Buscar();
    }

    private void Buscar()
    {
        if (dtpDesde.Value.Date > dtpHasta.Value.Date)
        {
            Mensajes.Advertencia("La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'.");
            return;
        }

        try
        {
            string? tipo = cboTipo.SelectedItem as string == TodosLosTipos ? null : cboTipo.SelectedItem as string;
            var lista = _repositorio.Listar(dtpDesde.Value, dtpHasta.Value, tipo);
            dgvMovimientos.DataSource = lista;
            lblResumen.Text = $"{lista.Count} movimiento(s) encontrados";
            if (lista.Count > 0) dgvMovimientos.Focus();
        }
        catch (Exception ex) { Mensajes.Error(ex); }
    }

    private void Seleccionar()
    {
        if (dgvMovimientos.CurrentRow?.DataBoundItem is not Movimiento m)
        {
            Mensajes.Advertencia("Seleccione un movimiento de la lista.");
            return;
        }
        MovimientoIdSeleccionado = m.MovimientoId;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnBuscar_Click(object? sender, EventArgs e) => Buscar();

    private void btnSeleccionar_Click(object? sender, EventArgs e) => Seleccionar();

    private void dgvMovimientos_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) Seleccionar();
    }

    private void dgvMovimientos_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.Handled = true;
            Seleccionar();
        }
    }

    /// <summary>Muestra en gris y tachado los movimientos anulados.</summary>
    private void dgvMovimientos_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        foreach (DataGridViewRow fila in dgvMovimientos.Rows)
        {
            if (fila.DataBoundItem is Movimiento { Anulado: true })
            {
                fila.DefaultCellStyle.ForeColor = Color.Gray;
                fila.DefaultCellStyle.Font = new Font(dgvMovimientos.Font, FontStyle.Strikeout);
            }
        }
    }
}
