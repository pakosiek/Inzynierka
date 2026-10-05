using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inzynierka.Migrations
{
    /// <inheritdoc />
    public partial class ZgloszeniaKomentarzy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "KomentarzId",
                table: "ZgloszeniaNaduzycia",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ZgloszeniaNaduzycia_KomentarzId",
                table: "ZgloszeniaNaduzycia",
                column: "KomentarzId");

            migrationBuilder.AddForeignKey(
                name: "FK_ZgloszeniaNaduzycia_Komentarze_KomentarzId",
                table: "ZgloszeniaNaduzycia",
                column: "KomentarzId",
                principalTable: "Komentarze",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ZgloszeniaNaduzycia_Komentarze_KomentarzId",
                table: "ZgloszeniaNaduzycia");

            migrationBuilder.DropIndex(
                name: "IX_ZgloszeniaNaduzycia_KomentarzId",
                table: "ZgloszeniaNaduzycia");

            migrationBuilder.DropColumn(
                name: "KomentarzId",
                table: "ZgloszeniaNaduzycia");
        }
    }
}
