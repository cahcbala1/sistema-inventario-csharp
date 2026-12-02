using Inventario.Datos.Entidades;

namespace Inventario.Datos.Repositorios.Interfaces;

/// <summary>
/// Repositorio del formulario encabezado/detalle. Los movimientos no se editan:
/// se registran (afectando la existencia) y, si hay un error, se anulan.
/// </summary>
public interface IMovimientoRepositorio
{
    /// <summary>Guarda encabezado y detalle en una sola transacción y actualiza el stock.</summary>
    int Registrar(Movimiento movimiento);

    /// <summary>Anula el movimiento y revierte su efecto en el stock.</summary>
    void Anular(int movimientoId);

    Movimiento? ObtenerPorId(int movimientoId);
    List<Movimiento> Listar(DateTime desde, DateTime hasta, string? tipo = null);
}
