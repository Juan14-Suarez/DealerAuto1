using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DealerAuto1.Migrations
{
    /// <inheritdoc />
    public partial class AddRequiredToSeguro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__Seguros__ID_Vehi__02084FDA",
                table: "Seguros");

            migrationBuilder.AlterColumn<int>(
                name: "ID_Vehiculo",
                table: "Seguros",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK__Seguros__ID_Vehi__02084FDA",
                table: "Seguros",
                column: "ID_Vehiculo",
                principalTable: "Vehiculos",
                principalColumn: "ID_Vehiculo",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__Seguros__ID_Vehi__02084FDA",
                table: "Seguros");

            migrationBuilder.AlterColumn<int>(
                name: "ID_Vehiculo",
                table: "Seguros",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK__Seguros__ID_Vehi__02084FDA",
                table: "Seguros",
                column: "ID_Vehiculo",
                principalTable: "Vehiculos",
                principalColumn: "ID_Vehiculo");
        }
    }
}
