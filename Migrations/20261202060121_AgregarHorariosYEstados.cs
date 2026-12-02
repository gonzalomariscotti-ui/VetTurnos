using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinarioPlus.Migrations;

/// <inheritdoc />
public partial class _20261202060121_AgregarHorariosYEstados : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "CostoTotal",
            table: "Turnos",
            type: "decimal(18,2)",
            nullable: false,
            defaultValue: 0m);

        migrationBuilder.AddColumn<bool>(
            name: "EsUrgencia",
            table: "Turnos",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "Hora",
            table: "Turnos",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "ObservacionesMedico",
            table: "Turnos",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CostoTotal",
            table: "Turnos");

        migrationBuilder.DropColumn(
            name: "EsUrgencia",
            table: "Turnos");

        migrationBuilder.DropColumn(
            name: "Hora",
            table: "Turnos");

        migrationBuilder.DropColumn(
            name: "ObservacionesMedico",
            table: "Turnos");
    }
}
