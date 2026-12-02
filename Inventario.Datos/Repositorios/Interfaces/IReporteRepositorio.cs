using Inventario.Datos.Entidades;

namespace Inventario.Datos.Repositorios.Interfaces;

public interface IReporteRepositorio
{
    /// <summary>Saldo inicial, entradas, salidas y saldo final por producto en un mes.</summary>
    List<ReporteMovimientoItem> MovimientosDelMes(int anio, int mes, int? categoriaId = null);
}
