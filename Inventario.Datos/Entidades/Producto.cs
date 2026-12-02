namespace Inventario.Datos.Entidades;

/// <summary>
/// Representa un artículo del inventario (tabla Producto).
/// </summary>
public class Producto
{
    public int ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public string UnidadMedida { get; set; } = "UND";
    public decimal PrecioCosto { get; set; }
    public decimal PrecioVenta { get; set; }
    public int StockMinimo { get; set; }

    /// <summary>Existencia actual. Solo se modifica a través de los movimientos.</summary>
    public int Stock { get; set; }
    public bool Activo { get; set; } = true;

    /// <summary>Nombre de la categoría (se llena al consultar, no se guarda).</summary>
    public string CategoriaNombre { get; set; } = string.Empty;

    /// <summary>Texto que se muestra en los ComboBox.</summary>
    public string Descripcion => $"{Codigo} - {Nombre}";

    public override string ToString() => Descripcion;
}
