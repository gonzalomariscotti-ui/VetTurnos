using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinarioPlus.Migrations;

/// <inheritdoc />
public partial class _20261202084048_SistemaRolesUsuarios : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ComentarioUrgencia",
            table: "Turnos",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "UsuarioId",
            table: "Turnos",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateTable(
            name: "Usuarios",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                NombreCompleto = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Rol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Usuarios", x => x.Id);
            });

        migrationBuilder.InsertData(
            table: "Usuarios",
            columns: new[] { "Id", "Email", "NombreCompleto", "Password", "Rol" },
            values: new object[] { 1, "admin@gmail.com", "Administrador Veterinaria", "admin123", "Admin" });

        migrationBuilder.CreateIndex(
            name: "IX_Turnos_UsuarioId",
            table: "Turnos",
            column: "UsuarioId");

        migrationBuilder.AddForeignKey(
            name: "FK_Turnos_Usuarios_UsuarioId",
            table: "Turnos",
            column: "UsuarioId",
            principalTable: "Usuarios",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Turnos_Usuarios_UsuarioId",
            table: "Turnos");

        migrationBuilder.DropTable(
            name: "Usuarios");

        migrationBuilder.DropIndex(
            name: "IX_Turnos_UsuarioId",
            table: "Turnos");

        migrationBuilder.DropColumn(
            name: "ComentarioUrgencia",
            table: "Turnos");

        migrationBuilder.DropColumn(
            name: "UsuarioId",
            table: "Turnos");
    }
}
