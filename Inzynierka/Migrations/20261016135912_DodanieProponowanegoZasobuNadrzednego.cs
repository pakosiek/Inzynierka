using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inzynierka.Migrations
{
    /// <inheritdoc />
    public partial class DodanieProponowanegoZasobuNadrzednego : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CzyProponujeZasobNadrzedny",
                table: "EdycjeZasobow",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ProponowanyZasobNadrzednyId",
                table: "EdycjeZasobow",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CzyProponujeZasobNadrzedny",
                table: "EdycjeZasobow");

            migrationBuilder.DropColumn(
                name: "ProponowanyZasobNadrzednyId",
                table: "EdycjeZasobow");
        }
    }
}
