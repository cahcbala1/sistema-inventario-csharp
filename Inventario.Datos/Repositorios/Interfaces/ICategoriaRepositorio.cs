using Inventario.Datos.Entidades;

namespace Inventario.Datos.Repositorios.Interfaces;

public interface ICategoriaRepositorio : IRepositorio<Categoria>
{
    List<Categoria> Buscar(string texto);
    List<Categoria> ObtenerActivas();
}
