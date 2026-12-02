namespace Inventario.Datos.Entidades;

/// <summary>
/// Encabezado de un movimiento de inventario (tabla Movimiento).
/// </summary>
public class Movimiento
{
    public int MovimientoId { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Today;
    public string TipoMovimiento { get; set; } = Entidades.TipoMovimiento.Compra;

    /// <summary>'E' = Entrada, 'S' = Salida.</summary>
    public char Naturaleza { get; set; }
    public string? Documento { get; set; }

    /// <summary>Proveedor o cliente relacionado con el movimiento.</summary>
    public string? Tercero { get; set; }
    public string? Observacion { get; set; }
    public decimal Total { get; set; }
    public bool Anulado { get; set; }
    public DateTime FechaRegistro { get; set; }

    public List<MovimientoDetalle> Detalles { get; set; } = [];

    public string NaturalezaTexto => Naturaleza == Entidades.TipoMovimiento.Entrada ? "Entrada" : "Salida";
    public string Estado => Anulado ? "ANULADO" : "ACTIVO";

    /// <summary>Recalcula el total a partir de los detalles.</summary>
    public void CalcularTotal() => Total = Detalles.Sum(d => d.Subtotal);
}
