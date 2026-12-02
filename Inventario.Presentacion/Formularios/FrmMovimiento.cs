using System.ComponentModel;
using Inventario.Datos.Entidades;
using Inventario.Datos.Repositorios;
using Inventario.Datos.Repositorios.Interfaces;
using Inventario.Presentacion.Utilidades;

namespace Inventario.Presentacion.Formularios;

/// <summary>
/// Formulario encabezado/detalle para registrar los movimientos que afectan el inventario
/// (compras, ventas y ajustes). También permite consultar y anular movimientos.
/// </summary>
public partial class FrmMovimiento : Form
{
    private readonly IMovimientoRepositorio _movimientoRepositorio = new MovimientoRepositorio();
    private readonly IProductoRepositorio _productoRepositorio = new ProductoRepositorio();

    private readonly BindingList<MovimientoDetalle> _detalles = [];
    private List<Producto> _productos = [];

    /// <summary>Movimiento mostrado en modo consulta (null cuando se está registrando uno nuevo).</summary>
    private Movimiento? _movimientoConsultado;

    private static readonly Color ColorEntrada = Color.SeaGreen;
    private static readonly Color ColorSalida = Color.Chocolate;

    public FrmMovimiento()
    {
        InitializeComponent();
        ConfigurarGrid();
    }

    private bool EnModoConsulta => _movimientoConsultado is not null;

    private bool HayCambiosPendientes => !EnModoConsulta && _detalles.Count > 0;

    private char NaturalezaSeleccionada =>
        cboTipo.SelectedItem is string tipo ? TipoMovimiento.ObtenerNaturaleza(tipo) : TipoMovimiento.Entrada;

    // =============================================================== Inicialización

    private void ConfigurarGrid()
    {
        EstiloGrid.Aplicar(dgvDetalle);
        EstiloGrid.Columna(dgvDetalle, nameof(MovimientoDetalle.ProductoCodigo), "Código", 50);
        EstiloGrid.Columna(dgvDetalle, nameof(MovimientoDetalle.ProductoNombre), "Producto", 160);
        EstiloGrid.Columna(dgvDetalle, nameof(MovimientoDetalle.Cantidad), "Cantidad", 40, "N0", derecha: true);
        EstiloGrid.Columna(dgvDetalle, nameof(MovimientoDetalle.PrecioUnitario), "Precio unitario", 50, "C2", derecha: true);
        EstiloGrid.Columna(dgvDetalle, nameof(MovimientoDetalle.Subtotal), "Subtotal", 50, "C2", derecha: true);
        dgvDetalle.DataSource = _detalles;
    }

    private void FrmMovimiento_Load(object? sender, EventArgs e)
    {
        cboTipo.Items.AddRange(TipoMovimiento.Todos.Cast<object>().ToArray());
        CargarProductos();
        NuevoMovimiento();
    }

    private void CargarProductos()
    {
        try
        {
            // Se llenan los Items directamente (sin DataSource) para que el combo
            // pueda quedar vacío (SelectedIndex = -1) después de agregar cada línea.
            _productos = _productoRepositorio.ObtenerActivos();
            cboProducto.BeginUpdate();
            cboProducto.Items.Clear();
            cboProducto.Items.AddRange(_productos.Cast<object>().ToArray());
            cboProducto.EndUpdate();
            cboProducto.SelectedIndex = -1;
            ActualizarInfoProducto();
        }
        catch (Exception ex) { Mensajes.Error(ex); }
    }

    // =============================================================== Modos del formulario

    private void NuevoMovimiento()
    {
        _movimientoConsultado = null;
        _detalles.Clear();

        txtNumero.Text = "(Nuevo)";
        dtpFecha.MaxDate = DateTimePicker.MaximumDateTime;
        dtpFecha.Value = DateTime.Today;
        dtpFecha.MaxDate = DateTime.Today; // no se permiten movimientos con fecha futura
        cboTipo.SelectedIndex = 0;
        txtDocumento.Clear();
        txtTercero.Clear();
        txtObservacion.Clear();
        lblEstado.Text = string.Empty;
        errorProvider.Clear();
        LimpiarLineaDetalle();

        AplicarModo();
        ActualizarTotal();
        cboTipo.Focus();
    }

    private void MostrarMovimiento(Movimiento m)
    {
        _movimientoConsultado = m;
        _detalles.Clear();

        txtNumero.Text = m.MovimientoId.ToString("D6");
        dtpFecha.MaxDate = DateTimePicker.MaximumDateTime;
        dtpFecha.Value = m.Fecha;
        cboTipo.SelectedItem = m.TipoMovimiento;
        txtDocumento.Text = m.Documento;
        txtTercero.Text = m.Tercero;
        txtObservacion.Text = m.Observacion;
        lblEstado.Text = m.Anulado ? "*** ANULADO ***" : $"Registrado {m.FechaRegistro:dd/MM/yyyy hh:mm tt}";
        lblEstado.ForeColor = m.Anulado ? Color.Firebrick : Color.DimGray;
        lblEstado.Font = new Font(lblEstado.Font.FontFamily, m.Anulado ? 10F : 8.5F, m.Anulado ? FontStyle.Bold : FontStyle.Regular);
        errorProvider.Clear();
        LimpiarLineaDetalle();

        foreach (var d in m.Detalles) _detalles.Add(d);

        AplicarModo();
        ActualizarTotal();
    }

    /// <summary>Habilita o bloquea los controles según si se registra o se consulta.</summary>
    private void AplicarModo()
    {
        bool edicion = !EnModoConsulta;

        dtpFecha.Enabled = edicion;
        cboTipo.Enabled = edicion;
        txtDocumento.ReadOnly = !edicion;
        txtTercero.ReadOnly = !edicion;
        txtObservacion.ReadOnly = !edicion;

        cboProducto.Enabled = edicion;
        nudCantidad.Enabled = edicion;
        nudPrecio.Enabled = edicion;
        btnAgregar.Enabled = edicion;
        btnQuitar.Enabled = edicion;
        lblAyuda.Visible = edicion;

        btnGuardar.Enabled = edicion;
        btnAnular.Enabled = EnModoConsulta && !_movimientoConsultado!.Anulado;

        AcceptButton = edicion ? btnAgregar : null;
        grpEncabezado.Text = edicion ? "Encabezado del movimiento (nuevo)" : "Encabezado del movimiento (consulta)";
    }

    // =============================================================== Encabezado

    private void cboTipo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cboTipo.SelectedItem is not string tipo) return;

        bool entrada = TipoMovimiento.ObtenerNaturaleza(tipo) == TipoMovimiento.Entrada;
        lblNaturaleza.Text = entrada ? "ENTRADA  (+ inventario)" : "SALIDA  (- inventario)";
        lblNaturaleza.BackColor = entrada ? ColorEntrada : ColorSalida;

        lblTercero.Text = tipo switch
        {
            TipoMovimiento.Compra => "Proveedor:",
            TipoMovimiento.Venta => "Cliente:",
            _ => "Responsable:"
        };

        if (!EnModoConsulta) SugerirPrecio();
    }

    // =============================================================== Detalle

    private Producto? ProductoSeleccionado => cboProducto.SelectedItem as Producto;

    private void cboProducto_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ActualizarInfoProducto();
        if (!EnModoConsulta) SugerirPrecio();
    }

    private void ActualizarInfoProducto()
    {
        if (ProductoSeleccionado is not { } p)
        {
            lblExistencia.Text = "Existencia: -";
            lblExistencia.ForeColor = Color.DimGray;
            return;
        }

        int disponible = p.Stock - CantidadEnDetalle(p.ProductoId);
        lblExistencia.Text = $"Existencia: {disponible:N0} {p.UnidadMedida}";
        lblExistencia.ForeColor = disponible <= p.StockMinimo ? Color.Firebrick : Color.DimGray;
    }

    /// <summary>Compras y ajustes usan el costo; las ventas usan el precio de venta.</summary>
    private void SugerirPrecio()
    {
        if (ProductoSeleccionado is not { } p) return;
        decimal precio = cboTipo.SelectedItem as string == TipoMovimiento.Venta ? p.PrecioVenta : p.PrecioCosto;
        nudPrecio.Value = Math.Min(precio, nudPrecio.Maximum);
    }

    private int CantidadEnDetalle(int productoId) =>
        _detalles.Where(d => d.ProductoId == productoId).Sum(d => d.Cantidad);

    private void btnAgregar_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();
        if (ProductoSeleccionado is not { } producto)
        {
            errorProvider.SetError(cboProducto, "Seleccione un producto.");
            cboProducto.Focus();
            return;
        }

        int cantidad = (int)nudCantidad.Value;
        decimal precio = nudPrecio.Value;

        if (NaturalezaSeleccionada == TipoMovimiento.Salida)
        {
            int disponible = producto.Stock - CantidadEnDetalle(producto.ProductoId);
            if (cantidad > disponible)
            {
                errorProvider.SetError(nudCantidad, $"Solo hay {disponible} disponibles.");
                Mensajes.Advertencia($"Existencia insuficiente de '{producto.Nombre}'.\n\n" +
                                     $"Disponible: {disponible:N0}   Solicitado: {cantidad:N0}");
                nudCantidad.Focus();
                return;
            }
        }
        if (precio == 0 && !Mensajes.Confirmar("El precio unitario es 0.00. ¿Desea agregarlo de todas formas?"))
        {
            nudPrecio.Focus();
            return;
        }

        // Si el producto ya está en el detalle, se suman las cantidades.
        var existente = _detalles.FirstOrDefault(d => d.ProductoId == producto.ProductoId);
        if (existente is not null)
        {
            existente.Cantidad += cantidad;
            existente.PrecioUnitario = precio;
            _detalles.ResetBindings();
        }
        else
        {
            _detalles.Add(new MovimientoDetalle
            {
                ProductoId = producto.ProductoId,
                ProductoCodigo = producto.Codigo,
                ProductoNombre = producto.Nombre,
                Cantidad = cantidad,
                PrecioUnitario = precio
            });
        }

        ActualizarTotal();
        LimpiarLineaDetalle();
        cboProducto.Focus();
    }

    private void LimpiarLineaDetalle()
    {
        cboProducto.SelectedIndex = -1;
        nudCantidad.Value = 1;
        nudPrecio.Value = 0;
        ActualizarInfoProducto();
    }

    private void QuitarLineaActual()
    {
        if (EnModoConsulta || dgvDetalle.CurrentRow?.DataBoundItem is not MovimientoDetalle detalle) return;
        _detalles.Remove(detalle);
        ActualizarTotal();
        ActualizarInfoProducto();
    }

    private void btnQuitar_Click(object? sender, EventArgs e) => QuitarLineaActual();

    private void dgvDetalle_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete)
        {
            QuitarLineaActual();
            e.Handled = true;
        }
    }

    /// <summary>Doble clic: la línea regresa a los campos de captura para corregirla.</summary>
    private void dgvDetalle_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (EnModoConsulta || e.RowIndex < 0 || dgvDetalle.Rows[e.RowIndex].DataBoundItem is not MovimientoDetalle d) return;

        _detalles.Remove(d);
        cboProducto.SelectedItem = _productos.FirstOrDefault(p => p.ProductoId == d.ProductoId);
        nudCantidad.Value = Math.Clamp(d.Cantidad, nudCantidad.Minimum, nudCantidad.Maximum);
        nudPrecio.Value = Math.Min(d.PrecioUnitario, nudPrecio.Maximum);
        ActualizarTotal();
        ActualizarInfoProducto();
        nudCantidad.Focus();
    }

    private void ActualizarTotal()
    {
        decimal total = _detalles.Sum(d => d.Subtotal);
        int unidades = _detalles.Sum(d => d.Cantidad);
        lblTotal.Text = $"{_detalles.Count} línea(s), {unidades:N0} unid.   Total: {total:C2}";
    }

    // =============================================================== Botones principales

    private bool ValidarMovimiento()
    {
        errorProvider.Clear();
        if (cboTipo.SelectedItem is null)
        {
            errorProvider.SetError(cboTipo, "Seleccione el tipo de movimiento.");
            return false;
        }
        if (_detalles.Count == 0)
        {
            errorProvider.SetError(cboProducto, "Agregue al menos un producto.");
            Mensajes.Advertencia("Debe agregar al menos un producto al detalle.");
            cboProducto.Focus();
            return false;
        }
        if (cboTipo.SelectedItem as string is TipoMovimiento.Compra or TipoMovimiento.Venta &&
            string.IsNullOrWhiteSpace(txtDocumento.Text))
        {
            errorProvider.SetError(txtDocumento, "Indique el número de factura u orden.");
            txtDocumento.Focus();
            return false;
        }
        return true;
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (EnModoConsulta || !ValidarMovimiento()) return;

        var movimiento = new Movimiento
        {
            Fecha = dtpFecha.Value.Date,
            TipoMovimiento = (string)cboTipo.SelectedItem!,
            Documento = txtDocumento.Text,
            Tercero = txtTercero.Text,
            Observacion = txtObservacion.Text,
            Detalles = [.. _detalles]
        };
        movimiento.CalcularTotal();

        if (!Mensajes.Confirmar($"¿Registrar {movimiento.TipoMovimiento} con {movimiento.Detalles.Count} producto(s) " +
                                $"por un total de {movimiento.Total:C2}?"))
            return;

        try
        {
            int id = _movimientoRepositorio.Registrar(movimiento);
            Mensajes.Informacion($"Movimiento No. {id:D6} registrado correctamente.\nLa existencia de los productos fue actualizada.");
            CargarProductos();
            MostrarMovimiento(_movimientoRepositorio.ObtenerPorId(id)!);
        }
        catch (Exception ex)
        {
            Mensajes.Error(ex);
            CargarProductos(); // refresca existencias por si cambiaron
        }
    }

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        if (HayCambiosPendientes && !Mensajes.Confirmar("Hay productos sin guardar. ¿Desea descartarlos?")) return;
        CargarProductos();
        NuevoMovimiento();
    }

    private void btnBuscar_Click(object? sender, EventArgs e)
    {
        if (HayCambiosPendientes && !Mensajes.Confirmar("Hay productos sin guardar. ¿Desea descartarlos?")) return;

        using var buscador = new FrmBuscarMovimiento();
        if (buscador.ShowDialog(this) != DialogResult.OK || buscador.MovimientoIdSeleccionado is not int id) return;

        try
        {
            var movimiento = _movimientoRepositorio.ObtenerPorId(id);
            if (movimiento is null)
            {
                Mensajes.Advertencia("El movimiento seleccionado ya no existe.");
                return;
            }
            MostrarMovimiento(movimiento);
        }
        catch (Exception ex) { Mensajes.Error(ex); }
    }

    private void btnAnular_Click(object? sender, EventArgs e)
    {
        if (_movimientoConsultado is not { Anulado: false } m) return;
        if (!Mensajes.Confirmar($"¿Está seguro de ANULAR el movimiento No. {m.MovimientoId:D6}?\n\n" +
                                "Se revertirá su efecto en la existencia de los productos.")) return;
        try
        {
            _movimientoRepositorio.Anular(m.MovimientoId);
            Mensajes.Informacion("Movimiento anulado. La existencia fue revertida.");
            CargarProductos();
            MostrarMovimiento(_movimientoRepositorio.ObtenerPorId(m.MovimientoId)!);
        }
        catch (Exception ex) { Mensajes.Error(ex); }
    }

    private void btnCerrar_Click(object? sender, EventArgs e) => Close();

    private void FrmMovimiento_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing && HayCambiosPendientes &&
            !Mensajes.Confirmar("Hay productos sin guardar. ¿Desea cerrar de todas formas?"))
        {
            e.Cancel = true;
        }
    }
}
