using Inventario.Datos.Entidades;
using Inventario.Datos.Repositorios;
using Inventario.Datos.Repositorios.Interfaces;
using Inventario.Presentacion.Utilidades;

namespace Inventario.Presentacion.Formularios;

/// <summary>
/// Mantenimiento (agregar, modificar, eliminar y buscar) de la tabla Producto.
/// </summary>
public partial class FrmProductos : Form
{
    private readonly IProductoRepositorio _repositorio = new ProductoRepositorio();
    private readonly ICategoriaRepositorio _categoriaRepositorio = new CategoriaRepositorio();
    private List<Producto> _productos = [];
    private bool _cargando;

    public FrmProductos()
    {
        InitializeComponent();
        ConfigurarGrid();
    }

    private void ConfigurarGrid()
    {
        EstiloGrid.Aplicar(dgvProductos);
        EstiloGrid.Columna(dgvProductos, nameof(Producto.Codigo), "Código", 45);
        EstiloGrid.Columna(dgvProductos, nameof(Producto.Nombre), "Nombre", 110);
        EstiloGrid.Columna(dgvProductos, nameof(Producto.CategoriaNombre), "Categoría", 55);
        EstiloGrid.Columna(dgvProductos, nameof(Producto.UnidadMedida), "Unidad", 35);
        EstiloGrid.Columna(dgvProductos, nameof(Producto.PrecioCosto), "P. Costo", 40, "C2", derecha: true);
        EstiloGrid.Columna(dgvProductos, nameof(Producto.PrecioVenta), "P. Venta", 40, "C2", derecha: true);
        EstiloGrid.Columna(dgvProductos, nameof(Producto.StockMinimo), "Mínimo", 35, "N0", derecha: true);
        EstiloGrid.Columna(dgvProductos, nameof(Producto.Stock), "Existencia", 40, "N0", derecha: true);
        EstiloGrid.ColumnaCheck(dgvProductos, nameof(Producto.Activo), "Activo", 30);
    }

    private void FrmProductos_Load(object? sender, EventArgs e)
    {
        CargarCategorias();
        CargarDatos();
        Limpiar();
    }

    /// <summary>Al volver a este formulario se refresca la existencia (pudo cambiar por un movimiento).</summary>
    private void FrmProductos_Activated(object? sender, EventArgs e)
    {
        if (!_cargando && IsHandleCreated && _productos.Count > 0)
        {
            int? actual = int.TryParse(txtId.Text, out int id) ? id : null;
            CargarCategorias();
            CargarDatos();
            if (actual is not null && _productos.FirstOrDefault(p => p.ProductoId == actual) is { } p)
                txtStock.Text = p.Stock.ToString("N0");
        }
    }

    private void CargarCategorias()
    {
        try
        {
            object? seleccion = cboCategoria.SelectedValue;
            cboCategoria.DataSource = _categoriaRepositorio.ObtenerActivas();
            cboCategoria.DisplayMember = nameof(Categoria.Nombre);
            cboCategoria.ValueMember = nameof(Categoria.CategoriaId);
            if (seleccion is not null) cboCategoria.SelectedValue = seleccion;
        }
        catch (Exception ex) { Mensajes.Error(ex); }
    }

    private void CargarDatos()
    {
        try
        {
            _cargando = true;
            string filtro = txtBuscar.Text.Trim();
            _productos = filtro.Length == 0 ? _repositorio.ObtenerTodos() : _repositorio.Buscar(filtro);
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = _productos;
            dgvProductos.ClearSelection();

            int bajoMinimo = _productos.Count(p => p.Activo && p.Stock <= p.StockMinimo);
            lblTotal.Text = $"{_productos.Count} registro(s)   |   {bajoMinimo} con existencia en o bajo el mínimo";
        }
        catch (Exception ex) { Mensajes.Error(ex); }
        finally { _cargando = false; }
    }

    private void Limpiar()
    {
        txtId.Clear();
        txtCodigo.Clear();
        txtNombre.Clear();
        cboCategoria.SelectedIndex = cboCategoria.Items.Count > 0 ? 0 : -1;
        cboUnidad.Text = "UND";
        nudPrecioCosto.Value = 0;
        nudPrecioVenta.Value = 0;
        nudStockMinimo.Value = 0;
        txtStock.Text = "0";
        chkActivo.Checked = true;
        errorProvider.Clear();
        btnEliminar.Enabled = false;
        grpDatos.Text = "Datos del producto (nuevo)";
        dgvProductos.ClearSelection();
        txtCodigo.Focus();
    }

    private void MostrarProducto(Producto p)
    {
        // Si la categoría está inactiva no aparece en el combo; se recarga incluyéndola.
        if (!cboCategoria.Items.Cast<Categoria>().Any(c => c.CategoriaId == p.CategoriaId))
        {
            var lista = _categoriaRepositorio.ObtenerActivas();
            if (_categoriaRepositorio.ObtenerPorId(p.CategoriaId) is { } inactiva) lista.Add(inactiva);
            cboCategoria.DataSource = lista;
        }

        txtId.Text = p.ProductoId.ToString();
        txtCodigo.Text = p.Codigo;
        txtNombre.Text = p.Nombre;
        cboCategoria.SelectedValue = p.CategoriaId;
        cboUnidad.Text = p.UnidadMedida;
        nudPrecioCosto.Value = Math.Min(p.PrecioCosto, nudPrecioCosto.Maximum);
        nudPrecioVenta.Value = Math.Min(p.PrecioVenta, nudPrecioVenta.Maximum);
        nudStockMinimo.Value = Math.Min(p.StockMinimo, nudStockMinimo.Maximum);
        txtStock.Text = p.Stock.ToString("N0");
        chkActivo.Checked = p.Activo;
        errorProvider.Clear();
        btnEliminar.Enabled = true;
        grpDatos.Text = "Datos del producto (modificando)";
    }

    private bool Validar()
    {
        errorProvider.Clear();
        bool valido = true;

        if (string.IsNullOrWhiteSpace(txtCodigo.Text))
        {
            errorProvider.SetError(txtCodigo, "El código es obligatorio.");
            valido = false;
        }
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            errorProvider.SetError(txtNombre, "El nombre es obligatorio.");
            valido = false;
        }
        if (cboCategoria.SelectedValue is not int)
        {
            errorProvider.SetError(cboCategoria, "Seleccione una categoría. Si no hay, regístrela primero.");
            valido = false;
        }
        if (string.IsNullOrWhiteSpace(cboUnidad.Text))
        {
            errorProvider.SetError(cboUnidad, "Indique la unidad de medida.");
            valido = false;
        }
        if (nudPrecioVenta.Value < nudPrecioCosto.Value &&
            !Mensajes.Confirmar("El precio de venta es menor que el precio de costo. ¿Desea continuar?"))
        {
            errorProvider.SetError(nudPrecioVenta, "Precio de venta menor que el costo.");
            valido = false;
        }
        return valido;
    }

    private void btnNuevo_Click(object? sender, EventArgs e) => Limpiar();

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (!Validar()) return;

        var producto = new Producto
        {
            ProductoId = int.TryParse(txtId.Text, out int id) ? id : 0,
            Codigo = txtCodigo.Text.Trim(),
            Nombre = txtNombre.Text.Trim(),
            CategoriaId = (int)cboCategoria.SelectedValue!,
            UnidadMedida = cboUnidad.Text.Trim(),
            PrecioCosto = nudPrecioCosto.Value,
            PrecioVenta = nudPrecioVenta.Value,
            StockMinimo = (int)nudStockMinimo.Value,
            Activo = chkActivo.Checked
        };

        try
        {
            if (producto.ProductoId == 0)
            {
                _repositorio.Insertar(producto);
                Mensajes.Informacion("Producto registrado correctamente.\n\nPara darle existencia registre una compra o un ajuste de entrada.");
            }
            else
            {
                _repositorio.Actualizar(producto);
                Mensajes.Informacion("Producto actualizado correctamente.");
            }
            CargarDatos();
            Limpiar();
        }
        catch (Exception ex) { Mensajes.Error(ex); }
    }

    private void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtId.Text, out int id)) return;
        if (!Mensajes.Confirmar($"¿Está seguro de eliminar el producto '{txtCodigo.Text} - {txtNombre.Text}'?")) return;

        try
        {
            _repositorio.Eliminar(id);
            Mensajes.Informacion("Producto eliminado.");
            CargarDatos();
            Limpiar();
        }
        catch (Exception ex) { Mensajes.Error(ex); }
    }

    private void btnCancelar_Click(object? sender, EventArgs e) => Limpiar();

    private void btnCerrar_Click(object? sender, EventArgs e) => Close();

    private void txtBuscar_TextChanged(object? sender, EventArgs e) => CargarDatos();

    private void dgvProductos_SelectionChanged(object? sender, EventArgs e)
    {
        if (_cargando || dgvProductos.SelectedRows.Count == 0 ||
            dgvProductos.SelectedRows[0].DataBoundItem is not Producto p)
            return;
        MostrarProducto(p);
    }

    /// <summary>Resalta en rojo los productos con existencia igual o menor al mínimo.</summary>
    private void dgvProductos_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        foreach (DataGridViewRow fila in dgvProductos.Rows)
        {
            if (fila.DataBoundItem is Producto { Activo: true } p && p.Stock <= p.StockMinimo)
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(255, 228, 225);
                fila.DefaultCellStyle.ForeColor = Color.DarkRed;
            }
            else if (fila.DataBoundItem is Producto { Activo: false })
            {
                fila.DefaultCellStyle.ForeColor = Color.Gray;
            }
        }
    }
}
