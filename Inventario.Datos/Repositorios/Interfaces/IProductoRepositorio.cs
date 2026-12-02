using Inventario.Datos.Entidades;

namespace Inventario.Datos.Repositorios.Interfaces;

public interface IProductoRepositorio : IRepositorio<Producto>
{
    List<Producto> Buscar(string texto);
    List<Producto> ObtenerActivos();
}
