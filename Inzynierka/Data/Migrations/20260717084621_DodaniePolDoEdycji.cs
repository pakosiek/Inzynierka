using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inzynierka.Data.Migrations
{
    /// <inheritdoc />
    public partial class DodaniePolDoEdycji : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProponowanaSciezkaOkladki",
                table: "EdycjeZasobow",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProponowaneGatunkiIds",
                table: "EdycjeZasobow",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProponowaneTytulyAlternatywne",
                table: "EdycjeZasobow",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProponowanyTytul",
                table: "EdycjeZasobow",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProponowanaSciezkaOkladki",
                table: "EdycjeZasobow");

            migrationBuilder.DropColumn(
                name: "ProponowaneGatunkiIds",
                table: "EdycjeZasobow");

            migrationBuilder.DropColumn(
                name: "ProponowaneTytulyAlternatywne",
                table: "EdycjeZasobow");

            migrationBuilder.DropColumn(
                name: "ProponowanyTytul",
                table: "EdycjeZasobow");
        }
    }
}
