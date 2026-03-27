using System;
using System.ComponentModel.DataAnnotations;

namespace PartidosAPI.DTOs;

public class CreateCompraDto
{
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "MontoUSDT debe ser mayor a 0")]
    public decimal MontoUSDT { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "MontoPesos debe ser mayor a 0")]
    public decimal MontoPesos { get; set; }

    [Required]
    public string Exchange { get; set; } = null!;
}
