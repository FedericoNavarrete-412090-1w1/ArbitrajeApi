using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartidosAPI.DTOs;
using PartidosAPI.Models;

namespace PartidosAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VentaController : ControllerBase
{
    private readonly AppDbContext _context;

    public VentaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Venta>>> GetAll()
    {
        return await _context.Ventas.OrderByDescending(v => v.Fecha).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Venta>> GetById(int id)
    {
        var venta = await _context.Ventas.FindAsync(id);
        if (venta == null)
            return NotFound();
        return Ok(venta);
    }

    [HttpPost]
    public async Task<ActionResult<Venta>> Create([FromBody] CreateVentaDto dto)
    {
        var venta = new Venta
        {
            Fecha = DateTime.Now,
            MontoUSDT = dto.MontoUSDT,
            MontoPesos = dto.MontoPesos,
            Exchange = dto.Exchange
        };

        _context.Ventas.Add(venta);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = venta.Id }, venta);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var venta = await _context.Ventas.FindAsync(id);
        if (venta == null)
            return NotFound();

        _context.Ventas.Remove(venta);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
