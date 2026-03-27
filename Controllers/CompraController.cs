using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartidosAPI.DTOs;
using PartidosAPI.Models;

namespace PartidosAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompraController : ControllerBase
{
    private readonly AppDbContext _context;

    public CompraController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Compra>>> GetAll()
    {
        return await _context.Compras.OrderByDescending(c => c.Fecha).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Compra>> GetById(int id)
    {
        var compra = await _context.Compras.FindAsync(id);
        if (compra == null)
            return NotFound();
        return Ok(compra);
    }

    [HttpPost]
    public async Task<ActionResult<Compra>> Create([FromBody] CreateCompraDto dto)
    {
        var compra = new Compra
        {
            Fecha = DateTime.Now,
            MontoUSDT = dto.MontoUSDT,
            MontoPesos = dto.MontoPesos,
            Exchange = dto.Exchange
        };

        _context.Compras.Add(compra);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = compra.Id }, compra);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var compra = await _context.Compras.FindAsync(id);
        if (compra == null)
            return NotFound();

        _context.Compras.Remove(compra);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
