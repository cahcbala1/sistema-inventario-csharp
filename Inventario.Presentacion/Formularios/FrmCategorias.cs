using Inventario.Datos.Entidades;
using Inventario.Datos.Repositorios;
using Inventario.Datos.Repositorios.Interfaces;
using Inventario.Presentacion.Utilidades;

namespace Inventario.Presentacion.Formularios;

/// <summary>
/// Mantenimiento (agregar, modificar, eliminar y buscar) de la tabla Categoria.
/// </summary>
public partial class FrmCategorias : Form
{
    private readonly ICategoriaRepositorio _repositorio = new CategoriaRepositorio();
    private List<Categoria> _categorias = [];
    private bool _cargando;

    public FrmCategorias()
    {
        InitializeComponent();
        ConfigurarGrid();
    }

    private void ConfigurarGrid()
    {
        EstiloGrid.Aplicar(dgvCategorias);
        EstiloGrid.Columna(dgvCategorias, nameof(Categoria.CategoriaId), "ID", 15);
        EstiloGrid.Columna(dgvCategorias, nameof(Categoria.Nombre), "Nombre", 40);
        EstiloGrid.Columna(dgvCategorias, nameof(Categoria.Descripcion), "Descripción", 80);
        EstiloGrid.ColumnaCheck(dgvCategorias, nameof(Categoria.Activo), "Activa", 15);
    }

    private void FrmCategorias_Load(object? sender, EventArgs e)
    {
        CargarDatos();
        Limpiar();
    }

    private void CargarDatos(int? seleccionarId = null)
    {
        try
        {
            _cargando = true;
            string filtro = txtBuscar.Text.Trim();
            _categorias = filtro.Length == 0 ? _repositorio.ObtenerTodos() : _repositorio.Buscar(filtro);
            dgvCategorias.DataSource = null;
            dgvCategorias.DataSource = _categorias;
            lblTotal.Text = $"{_categorias.Count} registro(s)";
            dgvCategorias.ClearSelection();

            if (seleccionarId is not null)
            {
                foreach (DataGridViewRow fila in dgvCategorias.Rows)
                {
                    if (fila.DataBoundItem is Categoria c && c.CategoriaId == seleccionarId)
                    {
                        fila.Selected = true;
                        dgvCategorias.CurrentCell = fila.Cells[1];
                        break;
                    }
                }
            }
        }
        catch (Exception ex) { Mensajes.Error(ex); }
        finally { _cargando = false; }
    }

    private void Limpiar()
    {
        txtId.Clear();
        txtNombre.Clear();
        txtDescripcion.Clear();
        chkActivo.Checked = true;
        errorProvider.Clear();
        btnEliminar.Enabled = false;
        grpDatos.Text = "Datos de la categoría (nueva)";
        dgvCategorias.ClearSelection();
        txtNombre.Focus();
    }

    private void MostrarCategoria(Categoria c)
    {
        txtId.Text = c.CategoriaId.ToString();
        txtNombre.Text = c.Nombre;
        txtDescripcion.Text = c.Descripcion;
        chkActivo.Checked = c.Activo;
        errorProvider.Clear();
        btnEliminar.Enabled = true;
        grpDatos.Text = "Datos de la categoría (modificando)";
    }

    private bool Validar()
    {
        errorProvider.Clear();
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            errorProvider.SetError(txtNombre, "El nombre es obligatorio.");
            txtNombre.Focus();
            return false;
        }
        return true;
    }

    private void btnNuevo_Click(object? sender, EventArgs e) => Limpiar();

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (!Validar()) return;

        var categoria = new Categoria
        {
            CategoriaId = int.TryParse(txtId.Text, out int id) ? id : 0,
            Nombre = txtNombre.Text.Trim(),
            Descripcion = txtDescripcion.Text.Trim(),
            Activo = chkActivo.Checked
        };

        try
        {
            if (categoria.CategoriaId == 0)
            {
                _repositorio.Insertar(categoria);
                Mensajes.Informacion("Categoría registrada correctamente.");
            }
            else
            {
                _repositorio.Actualizar(categoria);
                Mensajes.Informacion("Categoría actualizada correctamente.");
            }
            CargarDatos(categoria.CategoriaId);
            Limpiar();
        }
        catch (Exception ex) { Mensajes.Error(ex); }
    }

    private void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtId.Text, out int id)) return;
        if (!Mensajes.Confirmar($"¿Está seguro de eliminar la categoría '{txtNombre.Text}'?")) return;

        try
        {
            _repositorio.Eliminar(id);
            Mensajes.Informacion("Categoría eliminada.");
            CargarDatos();
            Limpiar();
        }
        catch (Exception ex) { Mensajes.Error(ex); }
    }

    private void btnCancelar_Click(object? sender, EventArgs e) => Limpiar();

    private void btnCerrar_Click(object? sender, EventArgs e) => Close();

    private void txtBuscar_TextChanged(object? sender, EventArgs e) => CargarDatos();

    private void dgvCategorias_SelectionChanged(object? sender, EventArgs e)
    {
        if (_cargando || dgvCategorias.SelectedRows.Count == 0 ||
            dgvCategorias.SelectedRows[0].DataBoundItem is not Categoria c)
            return;
        MostrarCategoria(c);
    }
}
