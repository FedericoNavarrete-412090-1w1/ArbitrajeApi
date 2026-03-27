using System;

namespace PartidosAPI.Models;

public class SaldoArbitraje
{
    public int Id { get; set; }
    public decimal SaldoRemanenteComprasUSDT { get; set; }
    public decimal SaldoRemanenteVentasUSDT { get; set; }
    public DateTime UltimaActualizacion { get; set; }
}
