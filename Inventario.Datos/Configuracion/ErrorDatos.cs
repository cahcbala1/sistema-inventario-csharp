using Microsoft.Data.SqlClient;

namespace Inventario.Datos.Configuracion;

/// <summary>
/// Excepción de la capa de datos con un mensaje entendible para el usuario.
/// </summary>
public class ErrorDatosException(string mensaje, Exception? interna = null) : Exception(mensaje, interna)
{
    /// <summary>Convierte los errores comunes de SQL Server en mensajes claros.</summary>
    public static ErrorDatosException Desde(SqlException ex, string entidad) => ex.Number switch
    {
        2627 or 2601 => new($"Ya existe un registro de {entidad} con el mismo valor único (nombre o código).", ex),
        547 when ex.Message.Contains("DELETE", StringComparison.OrdinalIgnoreCase)
            => new($"No se puede eliminar el registro de {entidad} porque está siendo utilizado por otros registros. Puede desactivarlo en su lugar.", ex),
        547 => new($"Los datos de {entidad} no cumplen las reglas de la base de datos (valores negativos o referencias inválidas).", ex),
        -2 => new("Se agotó el tiempo de espera de la base de datos.", ex),
        _ => new($"Error de base de datos ({entidad}): {ex.Message}", ex)
    };
}
