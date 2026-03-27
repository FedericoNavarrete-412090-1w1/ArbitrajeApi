using System;

namespace PartidosAPI.Models;

public class Compra
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public decimal MontoUSDT { get; set; }
    public decimal MontoPesos { get; set; }
    public string Exchange { get; set; } = null!;
}
