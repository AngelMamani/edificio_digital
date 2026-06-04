using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace edificio_digital.Entity.Migrations
{
    /// <inheritdoc />
    public partial class AddTiposEquipoYAmbienteEquipamiento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tipos_equipo",
                schema: "estructura",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tipos_equipo", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ambiente_equipamiento",
                schema: "estructura",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ambiente_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo_equipo_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cantidad = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ambiente_equipamiento", x => x.id);
                    table.ForeignKey(
                        name: "FK_ambiente_equipamiento_ambientes_ambiente_id",
                        column: x => x.ambiente_id,
                        principalSchema: "estructura",
                        principalTable: "ambientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ambiente_equipamiento_tipos_equipo_tipo_equipo_id",
                        column: x => x.tipo_equipo_id,
                        principalSchema: "estructura",
                        principalTable: "tipos_equipo",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ambiente_equipamiento_ambiente_id_tipo_equipo_id",
                schema: "estructura",
                table: "ambiente_equipamiento",
                columns: new[] { "ambiente_id", "tipo_equipo_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ambiente_equipamiento_tipo_equipo_id",
                schema: "estructura",
                table: "ambiente_equipamiento",
                column: "tipo_equipo_id");

            migrationBuilder.CreateIndex(
                name: "IX_tipos_equipo_codigo",
                schema: "estructura",
                table: "tipos_equipo",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tipos_equipo_nombre",
                schema: "estructura",
                table: "tipos_equipo",
                column: "nombre",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ambiente_equipamiento",
                schema: "estructura");

            migrationBuilder.DropTable(
                name: "tipos_equipo",
                schema: "estructura");
        }
    }
}
