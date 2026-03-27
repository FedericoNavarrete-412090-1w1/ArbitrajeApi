using System;

namespace PartidosAPI.Models;

public class Liquidacion
{
    public int Id { get; set; }
    public DateTime FechaLiquidacion { get; set; }
    public decimal TotalComprasUSDT { get; set; }
    public decimal TotalVentasUSDT { get; set; }
    public decimal TotalComprasPesos { get; set; }
    public decimal TotalVentasPesos { get; set; }
    public decimal GananciaPesos { get; set; }
    public decimal GananciaUSDT { get; set; }
    public decimal TipoCambioCompraPromedio { get; set; }
    public decimal TipoCambioVentaPromedio { get; set; }
}
