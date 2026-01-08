using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repositorios.Migrations
{
    /// <inheritdoc />
    public partial class arreglosCanje : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_UsuarioPuntos",
                table: "UsuarioPuntos");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "UsuarioPuntos",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsuarioPuntos",
                table: "UsuarioPuntos",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioPuntos_UsuarioId",
                table: "UsuarioPuntos",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_UsuarioPuntos",
                table: "UsuarioPuntos");

            migrationBuilder.DropIndex(
                name: "IX_UsuarioPuntos_UsuarioId",
                table: "UsuarioPuntos");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "UsuarioPuntos");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsuarioPuntos",
                table: "UsuarioPuntos",
                columns: new[] { "UsuarioId", "Fecha" });
        }
    }
}
