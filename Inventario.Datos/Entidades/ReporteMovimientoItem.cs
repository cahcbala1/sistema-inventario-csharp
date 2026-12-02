namespace Inventario.Datos.Entidades;

/// <summary>
/// Una fila del reporte de movimientos del mes.
/// </summary>
public class ReporteMovimientoItem
{
    public string Codigo { get; set; } = string.Empty;
    public string Producto { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public int SaldoInicial { get; set; }
    public int Entradas { get; set; }
    public int Salidas { get; set; }
    public int SaldoFinal => SaldoInicial + Entradas - Salidas;
    public decimal CostoUnitario { get; set; }
    public decimal ValorFinal => SaldoFinal * CostoUnitario;
}
