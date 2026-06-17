using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace edificio_digital.Entity.Migrations
{
    /// <inheritdoc />
    public partial class AddConfiguracionApariencia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "sistema");

            migrationBuilder.CreateTable(
                name: "configuracion_apariencia",
                schema: "sistema",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    modo_oscuro = table.Column<bool>(type: "boolean", nullable: false),
                    boton_primario = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    boton_hover = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    tabla_encabezado_fondo = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    tabla_encabezado_texto = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    tabla_fila_alterna = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    tabla_fila_hover = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    fondo_superficie = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    modificado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    modificado_por_usuario_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_configuracion_apariencia", x => x.id);
                    table.ForeignKey(
                        name: "FK_configuracion_apariencia_usuarios_modificado_por_usuario_id",
                        column: x => x.modificado_por_usuario_id,
                        principalSchema: "usuario",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_configuracion_apariencia_modificado_por_usuario_id",
                schema: "sistema",
                table: "configuracion_apariencia",
                column: "modificado_por_usuario_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "configuracion_apariencia",
                schema: "sistema");
        }
    }
}
