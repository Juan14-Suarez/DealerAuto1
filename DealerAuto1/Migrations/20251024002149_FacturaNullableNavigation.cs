using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DealerAuto1.Migrations
{
    /// <inheritdoc />
    public partial class FacturaNullableNavigation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Factura_Vehiculos_VehiculoIdVehiculo",
                table: "Factura");

            migrationBuilder.DropIndex(
                name: "IX_Factura_VehiculoIdVehiculo",
                table: "Factura");

            migrationBuilder.DropColumn(
                name: "VehiculoIdVehiculo",
                table: "Factura");

            migrationBuilder.CreateIndex(
                name: "IX_Factura_IdVehiculo",
                table: "Factura",
                column: "IdVehiculo");

            migrationBuilder.AddForeignKey(
                name: "FK_Factura_Vehiculos_IdVehiculo",
                table: "Factura",
                column: "IdVehiculo",
                principalTable: "Vehiculos",
                principalColumn: "ID_Vehiculo",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Factura_Vehiculos_IdVehiculo",
                table: "Factura");

            migrationBuilder.DropIndex(
                name: "IX_Factura_IdVehiculo",
                table: "Factura");

            migrationBuilder.AddColumn<int>(
                name: "VehiculoIdVehiculo",
                table: "Factura",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Factura_VehiculoIdVehiculo",
                table: "Factura",
                column: "VehiculoIdVehiculo");

            migrationBuilder.AddForeignKey(
                name: "FK_Factura_Vehiculos_VehiculoIdVehiculo",
                table: "Factura",
                column: "VehiculoIdVehiculo",
                principalTable: "Vehiculos",
                principalColumn: "ID_Vehiculo",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
