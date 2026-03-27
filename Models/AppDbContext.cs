using System;
using Microsoft.EntityFrameworkCore;

namespace PartidosAPI.Models;

public class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Compra> Compras { get; set; }
    public virtual DbSet<Venta> Ventas { get; set; }
    public virtual DbSet<Liquidacion> Liquidaciones { get; set; }
    public virtual DbSet<SaldoArbitraje> SaldosArbitraje { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Compra>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Exchange).HasMaxLength(50).IsUnicode(false);
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.MontoUSDT).HasColumnType("decimal(18,2)");
            entity.Property(e => e.MontoPesos).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Exchange).HasMaxLength(50).IsUnicode(false);
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.MontoUSDT).HasColumnType("decimal(18,2)");
            entity.Property(e => e.MontoPesos).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Liquidacion>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FechaLiquidacion).HasColumnType("datetime");
            entity.Property(e => e.TotalComprasUSDT).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TotalVentasUSDT).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TotalComprasPesos).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TotalVentasPesos).HasColumnType("decimal(18,2)");
            entity.Property(e => e.GananciaPesos).HasColumnType("decimal(18,2)");
            entity.Property(e => e.GananciaUSDT).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TipoCambioCompraPromedio).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TipoCambioVentaPromedio).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<SaldoArbitraje>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SaldoRemanenteComprasUSDT).HasColumnType("decimal(18,2)");
            entity.Property(e => e.SaldoRemanenteVentasUSDT).HasColumnType("decimal(18,2)");
            entity.Property(e => e.UltimaActualizacion).HasColumnType("datetime");
        });
    }
}
