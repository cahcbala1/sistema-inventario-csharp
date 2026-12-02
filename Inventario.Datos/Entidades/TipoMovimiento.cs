namespace Inventario.Datos.Entidades;

/// <summary>
/// Tipos de movimiento permitidos y si representan una entrada (E) o una salida (S).
/// </summary>
public static class TipoMovimiento
{
    public const string Compra = "COMPRA";
    public const string Venta = "VENTA";
    public const string AjusteEntrada = "AJUSTE ENTRADA";
    public const string AjusteSalida = "AJUSTE SALIDA";

    public const char Entrada = 'E';
    public const char Salida = 'S';

    public static readonly IReadOnlyList<string> Todos = [Compra, Venta, AjusteEntrada, AjusteSalida];

    /// <summary>Devuelve 'E' si el tipo suma al inventario o 'S' si resta.</summary>
    public static char ObtenerNaturaleza(string tipo) => tipo switch
    {
        Compra or AjusteEntrada => Entrada,
        Venta or AjusteSalida => Salida,
        _ => throw new ArgumentException($"Tipo de movimiento no válido: {tipo}", nameof(tipo))
    };
}
