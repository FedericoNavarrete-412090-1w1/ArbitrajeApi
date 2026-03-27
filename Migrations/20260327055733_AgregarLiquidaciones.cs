using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartidosAPI.Migrations
{
    /// <inheritdoc />
    public partial class AgregarLiquidaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Liquidaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaLiquidacion = table.Column<DateTime>(type: "datetime", nullable: false),
                    TotalComprasUSDT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalVentasUSDT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalComprasPesos = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalVentasPesos = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GananciaPesos = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GananciaUSDT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TipoCambioCompraPromedio = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TipoCambioVentaPromedio = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Liquidaciones", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Liquidaciones");
        }
    }
}
