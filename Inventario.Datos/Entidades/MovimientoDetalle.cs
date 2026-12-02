namespace Inventario.Datos.Entidades;

/// <summary>
/// Línea de detalle de un movimiento (tabla MovimientoDetalle).
/// </summary>
public class MovimientoDetalle
{
    public int MovimientoDetalleId { get; set; }
    public int MovimientoId { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal => Math.Round(Cantidad * PrecioUnitario, 2);

    // Datos informativos del producto (no se guardan en esta tabla)
    public string ProductoCodigo { get; set; } = string.Empty;
    public string ProductoNombre { get; set; } = string.Empty;
}
