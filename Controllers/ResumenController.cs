using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartidosAPI.Models;

namespace PartidosAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResumenController : ControllerBase
{
    private readonly AppDbContext _context;
    private const decimal MONTO_LIQUIDACION = 1000m;

    public ResumenController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<object>> GetResumen()
    {
        var compras = await _context.Compras.ToListAsync();
        var ventas = await _context.Ventas.ToListAsync();
        var saldo = await _context.SaldosArbitraje.FirstOrDefaultAsync();

        decimal saldoRemanenteCompras = saldo?.SaldoRemanenteComprasUSDT ?? 0;
        decimal saldoRemanenteVentas = saldo?.SaldoRemanenteVentasUSDT ?? 0;

        decimal totalComprasUSDT = compras.Sum(c => c.MontoUSDT);
        decimal totalVentasUSDT = ventas.Sum(v => v.MontoUSDT);
        decimal totalComprasPesos = compras.Sum(c => c.MontoPesos);
        decimal totalVentasPesos = ventas.Sum(v => v.MontoPesos);

        decimal totalComprasConRemanente = totalComprasUSDT + saldoRemanenteCompras;
        decimal totalVentasConRemanente = totalVentasUSDT + saldoRemanenteVentas;

        decimal montoLiquidable = Math.Min(totalComprasConRemanente, totalVentasConRemanente);
        int bloquesLiquidables = (int)(montoLiquidable / MONTO_LIQUIDACION);

        decimal progresoCompras = totalComprasConRemanente > 0 
            ? (totalComprasConRemanente % MONTO_LIQUIDACION) / MONTO_LIQUIDACION * 100 
            : 0;
        decimal progresoVentas = totalVentasConRemanente > 0 
            ? (totalVentasConRemanente % MONTO_LIQUIDACION) / MONTO_LIQUIDACION * 100 
            : 0;

        decimal tipoCambioPromedioCompra = 0;
        decimal tipoCambioPromedioVenta = 0;

        if (totalComprasUSDT > 0)
        {
            tipoCambioPromedioCompra = totalComprasPesos / totalComprasUSDT;
        }
        else if (saldoRemanenteCompras > 0)
        {
            tipoCambioPromedioCompra = 0;
        }

        if (totalVentasUSDT > 0)
        {
            tipoCambioPromedioVenta = totalVentasPesos / totalVentasUSDT;
        }

        return Ok(new
        {
            SaldoRemanenteComprasUSDT = saldoRemanenteCompras,
            SaldoRemanenteVentasUSDT = saldoRemanenteVentas,
            TotalOperacionesUSDT = totalComprasConRemanente + totalVentasConRemanente,
            TotalComprasUSDT = totalComprasUSDT,
            TotalVentasUSDT = totalVentasUSDT,
            TotalOperacionesPesos = totalComprasPesos + totalVentasPesos,
            TotalComprasPesos = totalComprasPesos,
            TotalVentasPesos = totalVentasPesos,
            TotalComprasConRemanente = totalComprasConRemanente,
            TotalVentasConRemanente = totalVentasConRemanente,
            MontoLiquidable = bloquesLiquidables * MONTO_LIQUIDACION,
            BloquesLiquidables = bloquesLiquidables,
            PuedeLiquidar = bloquesLiquidables > 0,
            MontoPorBloque = MONTO_LIQUIDACION,
            ProgresoCompras = Math.Min(100, (double)progresoCompras),
            ProgresoVentas = Math.Min(100, (double)progresoVentas),
            TipoCambioCompraPromedio = tipoCambioPromedioCompra,
            TipoCambioVentaPromedio = tipoCambioPromedioVenta
        });
    }

    [HttpPost("liquidar")]
    public async Task<ActionResult<object>> Liquidar()
    {
        var compras = await _context.Compras.ToListAsync();
        var ventas = await _context.Ventas.ToListAsync();
        var saldo = await _context.SaldosArbitraje.FirstOrDefaultAsync();

        decimal saldoRemanenteCompras = saldo?.SaldoRemanenteComprasUSDT ?? 0;
        decimal saldoRemanenteVentas = saldo?.SaldoRemanenteVentasUSDT ?? 0;

        decimal totalComprasUSDT = compras.Sum(c => c.MontoUSDT);
        decimal totalVentasUSDT = ventas.Sum(v => v.MontoUSDT);
        decimal totalComprasPesos = compras.Sum(c => c.MontoPesos);
        decimal totalVentasPesos = ventas.Sum(v => v.MontoPesos);

        decimal totalConRemanenteCompras = totalComprasUSDT + saldoRemanenteCompras;
        decimal totalConRemanenteVentas = totalVentasUSDT + saldoRemanenteVentas;

        decimal montoLiquidable = Math.Min(totalConRemanenteCompras, totalConRemanenteVentas);
        int bloquesLiquidables = (int)(montoLiquidable / MONTO_LIQUIDACION);

        if (bloquesLiquidables == 0)
        {
            return BadRequest(new { message = $"Debe tener al menos ${MONTO_LIQUIDACION} USDT en compras y ventas para liquidar" });
        }

        decimal usdtALiquidar = bloquesLiquidables * MONTO_LIQUIDACION;
        decimal nuevoRemanenteCompras = totalConRemanenteCompras - usdtALiquidar;
        decimal nuevoRemanenteVentas = totalConRemanenteVentas - usdtALiquidar;

        decimal tipoCambioPromedioCompra = totalComprasUSDT > 0 ? totalComprasPesos / totalComprasUSDT : 0;
        decimal tipoCambioPromedioVenta = totalVentasUSDT > 0 ? totalVentasPesos / totalVentasUSDT : 0;

        decimal pesosInvertidos = usdtALiquidar * tipoCambioPromedioCompra;
        decimal pesosRecuperados = usdtALiquidar * tipoCambioPromedioVenta;
        decimal gananciaPesos = pesosRecuperados - pesosInvertidos;

        var liquidacion = new Liquidacion
        {
            FechaLiquidacion = DateTime.Now,
            TotalComprasUSDT = usdtALiquidar,
            TotalVentasUSDT = usdtALiquidar,
            TotalComprasPesos = pesosInvertidos,
            TotalVentasPesos = pesosRecuperados,
            GananciaPesos = gananciaPesos,
            GananciaUSDT = 0,
            TipoCambioCompraPromedio = tipoCambioPromedioCompra,
            TipoCambioVentaPromedio = tipoCambioPromedioVenta
        };

        _context.Liquidaciones.Add(liquidacion);
        _context.Compras.RemoveRange(compras);
        _context.Ventas.RemoveRange(ventas);

        if (saldo != null)
        {
            saldo.SaldoRemanenteComprasUSDT = nuevoRemanenteCompras;
            saldo.SaldoRemanenteVentasUSDT = nuevoRemanenteVentas;
            saldo.UltimaActualizacion = DateTime.Now;
        }
        else
        {
            _context.SaldosArbitraje.Add(new SaldoArbitraje
            {
                SaldoRemanenteComprasUSDT = nuevoRemanenteCompras,
                SaldoRemanenteVentasUSDT = nuevoRemanenteVentas,
                UltimaActualizacion = DateTime.Now
            });
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            liquidacion,
            BloquesLiquidados = bloquesLiquidables,
            NuevoRemanenteCompras = nuevoRemanenteCompras,
            NuevoRemanenteVentas = nuevoRemanenteVentas,
            GananciaTotalPesos = gananciaPesos
        });
    }

    [HttpGet("liquidaciones")]
    public async Task<ActionResult<List<Liquidacion>>> GetLiquidaciones()
    {
        return await _context.Liquidaciones.OrderByDescending(l => l.FechaLiquidacion).ToListAsync();
    }

    [HttpPost("reiniciar")]
    public async Task<ActionResult> Reiniciar()
    {
        var saldo = await _context.SaldosArbitraje.FirstOrDefaultAsync();
        if (saldo != null)
        {
            _context.SaldosArbitraje.Remove(saldo);
        }
        await _context.SaveChangesAsync();
        return Ok(new { message = "Saldos reiniciados" });
    }
}
