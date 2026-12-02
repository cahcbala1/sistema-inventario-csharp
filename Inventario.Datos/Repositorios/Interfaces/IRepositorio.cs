namespace Inventario.Datos.Repositorios.Interfaces;

/// <summary>
/// Contrato genérico del patrón repositorio para los catálogos (CRUD).
/// </summary>
/// <typeparam name="T">Entidad que maneja el repositorio.</typeparam>
public interface IRepositorio<T> where T : class
{
    List<T> ObtenerTodos();
    T? ObtenerPorId(int id);
    int Insertar(T entidad);
    void Actualizar(T entidad);
    void Eliminar(int id);
}
