using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace edificio_digital.Entity.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTipoAmbienteOrdenActivo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "orden",
                schema: "estructura",
                table: "tipos_ambiente");

            migrationBuilder.DropColumn(
                name: "activo",
                schema: "estructura",
                table: "tipos_ambiente");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "activo",
                schema: "estructura",
                table: "tipos_ambiente",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "orden",
                schema: "estructura",
                table: "tipos_ambiente",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
