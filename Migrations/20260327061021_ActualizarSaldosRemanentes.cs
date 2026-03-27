using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartidosAPI.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarSaldosRemanentes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SaldoUSDT",
                table: "SaldosArbitraje",
                newName: "SaldoRemanenteVentasUSDT");

            migrationBuilder.RenameColumn(
                name: "SaldoPesos",
                table: "SaldosArbitraje",
                newName: "SaldoRemanenteComprasUSDT");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SaldoRemanenteVentasUSDT",
                table: "SaldosArbitraje",
                newName: "SaldoUSDT");

            migrationBuilder.RenameColumn(
                name: "SaldoRemanenteComprasUSDT",
                table: "SaldosArbitraje",
                newName: "SaldoPesos");
        }
    }
}
