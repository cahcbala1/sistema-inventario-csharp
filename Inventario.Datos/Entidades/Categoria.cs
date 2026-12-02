namespace Inventario.Datos.Entidades;

/// <summary>
/// Representa una categoría de productos (tabla Categoria).
/// </summary>
public class Categoria
{
    public int CategoriaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;

    public override string ToString() => Nombre;
}
