using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace edificio_digital.Entity.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditoriaTrazabilidadCatalogo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "creado_en",
                schema: "estructura",
                table: "tipos_equipo",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "creado_por_usuario_id",
                schema: "estructura",
                table: "tipos_equipo",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "modificado_en",
                schema: "estructura",
                table: "tipos_equipo",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "modificado_por_usuario_id",
                schema: "estructura",
                table: "tipos_equipo",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "creado_en",
                schema: "estructura",
                table: "tipos_ambiente",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "creado_por_usuario_id",
                schema: "estructura",
                table: "tipos_ambiente",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "modificado_en",
                schema: "estructura",
                table: "tipos_ambiente",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "modificado_por_usuario_id",
                schema: "estructura",
                table: "tipos_ambiente",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "creado_en",
                schema: "estructura",
                table: "sedes",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "creado_por_usuario_id",
                schema: "estructura",
                table: "sedes",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "modificado_en",
                schema: "estructura",
                table: "sedes",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "modificado_por_usuario_id",
                schema: "estructura",
                table: "sedes",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "creado_en",
                schema: "estructura",
                table: "pisos",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "creado_por_usuario_id",
                schema: "estructura",
                table: "pisos",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "modificado_en",
                schema: "estructura",
                table: "pisos",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "modificado_por_usuario_id",
                schema: "estructura",
                table: "pisos",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "creado_en",
                schema: "estructura",
                table: "edificios",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "creado_por_usuario_id",
                schema: "estructura",
                table: "edificios",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "modificado_en",
                schema: "estructura",
                table: "edificios",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "modificado_por_usuario_id",
                schema: "estructura",
                table: "edificios",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "creado_en",
                schema: "estructura",
                table: "dependencias",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "creado_por_usuario_id",
                schema: "estructura",
                table: "dependencias",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "modificado_en",
                schema: "estructura",
                table: "dependencias",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "modificado_por_usuario_id",
                schema: "estructura",
                table: "dependencias",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "creado_en",
                schema: "estructura",
                table: "ambientes",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "creado_por_usuario_id",
                schema: "estructura",
                table: "ambientes",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "modificado_en",
                schema: "estructura",
                table: "ambientes",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "modificado_por_usuario_id",
                schema: "estructura",
                table: "ambientes",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tipos_equipo_creado_por_usuario_id",
                schema: "estructura",
                table: "tipos_equipo",
                column: "creado_por_usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_tipos_equipo_modificado_por_usuario_id",
                schema: "estructura",
                table: "tipos_equipo",
                column: "modificado_por_usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_tipos_ambiente_creado_por_usuario_id",
                schema: "estructura",
                table: "tipos_ambiente",
                column: "creado_por_usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_tipos_ambiente_modificado_por_usuario_id",
                schema: "estructura",
                table: "tipos_ambiente",
                column: "modificado_por_usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_sedes_creado_por_usuario_id",
                schema: "estructura",
                table: "sedes",
                column: "creado_por_usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_sedes_modificado_por_usuario_id",
                schema: "estructura",
                table: "sedes",
                column: "modificado_por_usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_pisos_creado_por_usuario_id",
                schema: "estructura",
                table: "pisos",
                column: "creado_por_usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_pisos_modificado_por_usuario_id",
                schema: "estructura",
                table: "pisos",
                column: "modificado_por_usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_edificios_creado_por_usuario_id",
                schema: "estructura",
                table: "edificios",
                column: "creado_por_usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_edificios_modificado_por_usuario_id",
                schema: "estructura",
                table: "edificios",
                column: "modificado_por_usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_dependencias_creado_por_usuario_id",
                schema: "estructura",
                table: "dependencias",
                column: "creado_por_usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_dependencias_modificado_por_usuario_id",
                schema: "estructura",
                table: "dependencias",
                column: "modificado_por_usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_ambientes_creado_por_usuario_id",
                schema: "estructura",
                table: "ambientes",
                column: "creado_por_usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_ambientes_modificado_por_usuario_id",
                schema: "estructura",
                table: "ambientes",
                column: "modificado_por_usuario_id");

            migrationBuilder.AddForeignKey(
                name: "FK_ambientes_usuarios_creado_por_usuario_id",
                schema: "estructura",
                table: "ambientes",
                column: "creado_por_usuario_id",
                principalSchema: "usuario",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ambientes_usuarios_modificado_por_usuario_id",
                schema: "estructura",
                table: "ambientes",
                column: "modificado_por_usuario_id",
                principalSchema: "usuario",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_dependencias_usuarios_creado_por_usuario_id",
                schema: "estructura",
                table: "dependencias",
                column: "creado_por_usuario_id",
                principalSchema: "usuario",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_dependencias_usuarios_modificado_por_usuario_id",
                schema: "estructura",
                table: "dependencias",
                column: "modificado_por_usuario_id",
                principalSchema: "usuario",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_edificios_usuarios_creado_por_usuario_id",
                schema: "estructura",
                table: "edificios",
                column: "creado_por_usuario_id",
                principalSchema: "usuario",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_edificios_usuarios_modificado_por_usuario_id",
                schema: "estructura",
                table: "edificios",
                column: "modificado_por_usuario_id",
                principalSchema: "usuario",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_pisos_usuarios_creado_por_usuario_id",
                schema: "estructura",
                table: "pisos",
                column: "creado_por_usuario_id",
                principalSchema: "usuario",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_pisos_usuarios_modificado_por_usuario_id",
                schema: "estructura",
                table: "pisos",
                column: "modificado_por_usuario_id",
                principalSchema: "usuario",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_sedes_usuarios_creado_por_usuario_id",
                schema: "estructura",
                table: "sedes",
                column: "creado_por_usuario_id",
                principalSchema: "usuario",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_sedes_usuarios_modificado_por_usuario_id",
                schema: "estructura",
                table: "sedes",
                column: "modificado_por_usuario_id",
                principalSchema: "usuario",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_tipos_ambiente_usuarios_creado_por_usuario_id",
                schema: "estructura",
                table: "tipos_ambiente",
                column: "creado_por_usuario_id",
                principalSchema: "usuario",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_tipos_ambiente_usuarios_modificado_por_usuario_id",
                schema: "estructura",
                table: "tipos_ambiente",
                column: "modificado_por_usuario_id",
                principalSchema: "usuario",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_tipos_equipo_usuarios_creado_por_usuario_id",
                schema: "estructura",
                table: "tipos_equipo",
                column: "creado_por_usuario_id",
                principalSchema: "usuario",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_tipos_equipo_usuarios_modificado_por_usuario_id",
                schema: "estructura",
                table: "tipos_equipo",
                column: "modificado_por_usuario_id",
                principalSchema: "usuario",
                principalTable: "usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ambientes_usuarios_creado_por_usuario_id",
                schema: "estructura",
                table: "ambientes");

            migrationBuilder.DropForeignKey(
                name: "FK_ambientes_usuarios_modificado_por_usuario_id",
                schema: "estructura",
                table: "ambientes");

            migrationBuilder.DropForeignKey(
                name: "FK_dependencias_usuarios_creado_por_usuario_id",
                schema: "estructura",
                table: "dependencias");

            migrationBuilder.DropForeignKey(
                name: "FK_dependencias_usuarios_modificado_por_usuario_id",
                schema: "estructura",
                table: "dependencias");

            migrationBuilder.DropForeignKey(
                name: "FK_edificios_usuarios_creado_por_usuario_id",
                schema: "estructura",
                table: "edificios");

            migrationBuilder.DropForeignKey(
                name: "FK_edificios_usuarios_modificado_por_usuario_id",
                schema: "estructura",
                table: "edificios");

            migrationBuilder.DropForeignKey(
                name: "FK_pisos_usuarios_creado_por_usuario_id",
                schema: "estructura",
                table: "pisos");

            migrationBuilder.DropForeignKey(
                name: "FK_pisos_usuarios_modificado_por_usuario_id",
                schema: "estructura",
                table: "pisos");

            migrationBuilder.DropForeignKey(
                name: "FK_sedes_usuarios_creado_por_usuario_id",
                schema: "estructura",
                table: "sedes");

            migrationBuilder.DropForeignKey(
                name: "FK_sedes_usuarios_modificado_por_usuario_id",
                schema: "estructura",
                table: "sedes");

            migrationBuilder.DropForeignKey(
                name: "FK_tipos_ambiente_usuarios_creado_por_usuario_id",
                schema: "estructura",
                table: "tipos_ambiente");

            migrationBuilder.DropForeignKey(
                name: "FK_tipos_ambiente_usuarios_modificado_por_usuario_id",
                schema: "estructura",
                table: "tipos_ambiente");

            migrationBuilder.DropForeignKey(
                name: "FK_tipos_equipo_usuarios_creado_por_usuario_id",
                schema: "estructura",
                table: "tipos_equipo");

            migrationBuilder.DropForeignKey(
                name: "FK_tipos_equipo_usuarios_modificado_por_usuario_id",
                schema: "estructura",
                table: "tipos_equipo");

            migrationBuilder.DropIndex(
                name: "IX_tipos_equipo_creado_por_usuario_id",
                schema: "estructura",
                table: "tipos_equipo");

            migrationBuilder.DropIndex(
                name: "IX_tipos_equipo_modificado_por_usuario_id",
                schema: "estructura",
                table: "tipos_equipo");

            migrationBuilder.DropIndex(
                name: "IX_tipos_ambiente_creado_por_usuario_id",
                schema: "estructura",
                table: "tipos_ambiente");

            migrationBuilder.DropIndex(
                name: "IX_tipos_ambiente_modificado_por_usuario_id",
                schema: "estructura",
                table: "tipos_ambiente");

            migrationBuilder.DropIndex(
                name: "IX_sedes_creado_por_usuario_id",
                schema: "estructura",
                table: "sedes");

            migrationBuilder.DropIndex(
                name: "IX_sedes_modificado_por_usuario_id",
                schema: "estructura",
                table: "sedes");

            migrationBuilder.DropIndex(
                name: "IX_pisos_creado_por_usuario_id",
                schema: "estructura",
                table: "pisos");

            migrationBuilder.DropIndex(
                name: "IX_pisos_modificado_por_usuario_id",
                schema: "estructura",
                table: "pisos");

            migrationBuilder.DropIndex(
                name: "IX_edificios_creado_por_usuario_id",
                schema: "estructura",
                table: "edificios");

            migrationBuilder.DropIndex(
                name: "IX_edificios_modificado_por_usuario_id",
                schema: "estructura",
                table: "edificios");

            migrationBuilder.DropIndex(
                name: "IX_dependencias_creado_por_usuario_id",
                schema: "estructura",
                table: "dependencias");

            migrationBuilder.DropIndex(
                name: "IX_dependencias_modificado_por_usuario_id",
                schema: "estructura",
                table: "dependencias");

            migrationBuilder.DropIndex(
                name: "IX_ambientes_creado_por_usuario_id",
                schema: "estructura",
                table: "ambientes");

            migrationBuilder.DropIndex(
                name: "IX_ambientes_modificado_por_usuario_id",
                schema: "estructura",
                table: "ambientes");

            migrationBuilder.DropColumn(
                name: "creado_en",
                schema: "estructura",
                table: "tipos_equipo");

            migrationBuilder.DropColumn(
                name: "creado_por_usuario_id",
                schema: "estructura",
                table: "tipos_equipo");

            migrationBuilder.DropColumn(
                name: "modificado_en",
                schema: "estructura",
                table: "tipos_equipo");

            migrationBuilder.DropColumn(
                name: "modificado_por_usuario_id",
                schema: "estructura",
                table: "tipos_equipo");

            migrationBuilder.DropColumn(
                name: "creado_en",
                schema: "estructura",
                table: "tipos_ambiente");

            migrationBuilder.DropColumn(
                name: "creado_por_usuario_id",
                schema: "estructura",
                table: "tipos_ambiente");

            migrationBuilder.DropColumn(
                name: "modificado_en",
                schema: "estructura",
                table: "tipos_ambiente");

            migrationBuilder.DropColumn(
                name: "modificado_por_usuario_id",
                schema: "estructura",
                table: "tipos_ambiente");

            migrationBuilder.DropColumn(
                name: "creado_en",
                schema: "estructura",
                table: "sedes");

            migrationBuilder.DropColumn(
                name: "creado_por_usuario_id",
                schema: "estructura",
                table: "sedes");

            migrationBuilder.DropColumn(
                name: "modificado_en",
                schema: "estructura",
                table: "sedes");

            migrationBuilder.DropColumn(
                name: "modificado_por_usuario_id",
                schema: "estructura",
                table: "sedes");

            migrationBuilder.DropColumn(
                name: "creado_en",
                schema: "estructura",
                table: "pisos");

            migrationBuilder.DropColumn(
                name: "creado_por_usuario_id",
                schema: "estructura",
                table: "pisos");

            migrationBuilder.DropColumn(
                name: "modificado_en",
                schema: "estructura",
                table: "pisos");

            migrationBuilder.DropColumn(
                name: "modificado_por_usuario_id",
                schema: "estructura",
                table: "pisos");

            migrationBuilder.DropColumn(
                name: "creado_en",
                schema: "estructura",
                table: "edificios");

            migrationBuilder.DropColumn(
                name: "creado_por_usuario_id",
                schema: "estructura",
                table: "edificios");

            migrationBuilder.DropColumn(
                name: "modificado_en",
                schema: "estructura",
                table: "edificios");

            migrationBuilder.DropColumn(
                name: "modificado_por_usuario_id",
                schema: "estructura",
                table: "edificios");

            migrationBuilder.DropColumn(
                name: "creado_en",
                schema: "estructura",
                table: "dependencias");

            migrationBuilder.DropColumn(
                name: "creado_por_usuario_id",
                schema: "estructura",
                table: "dependencias");

            migrationBuilder.DropColumn(
                name: "modificado_en",
                schema: "estructura",
                table: "dependencias");

            migrationBuilder.DropColumn(
                name: "modificado_por_usuario_id",
                schema: "estructura",
                table: "dependencias");

            migrationBuilder.DropColumn(
                name: "creado_en",
                schema: "estructura",
                table: "ambientes");

            migrationBuilder.DropColumn(
                name: "creado_por_usuario_id",
                schema: "estructura",
                table: "ambientes");

            migrationBuilder.DropColumn(
                name: "modificado_en",
                schema: "estructura",
                table: "ambientes");

            migrationBuilder.DropColumn(
                name: "modificado_por_usuario_id",
                schema: "estructura",
                table: "ambientes");
        }
    }
}
