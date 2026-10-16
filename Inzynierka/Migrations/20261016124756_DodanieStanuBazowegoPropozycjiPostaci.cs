using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inzynierka.Migrations
{
    /// <inheritdoc />
    public partial class DodanieStanuBazowegoPropozycjiPostaci : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BazowaSciezkaZdjecia",
                table: "EdycjePostaci",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BazoweImieINazwisko",
                table: "EdycjePostaci",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BazowyOpis",
                table: "EdycjePostaci",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BazowaSciezkaZdjecia",
                table: "EdycjePostaci");

            migrationBuilder.DropColumn(
                name: "BazoweImieINazwisko",
                table: "EdycjePostaci");

            migrationBuilder.DropColumn(
                name: "BazowyOpis",
                table: "EdycjePostaci");
        }
    }
}
