using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inzynierka.Data.Migrations
{
    /// <inheritdoc />
    public partial class DodaniePseudonimu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UzytkownikId",
                table: "ZasobyCyfrowe",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "UzytkownikId",
                table: "Oceny",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "UzytkownikId",
                table: "Komentarze",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Pseudonim",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_ZasobyCyfrowe_UzytkownikId",
                table: "ZasobyCyfrowe",
                column: "UzytkownikId");

            migrationBuilder.CreateIndex(
                name: "IX_Oceny_UzytkownikId",
                table: "Oceny",
                column: "UzytkownikId");

            migrationBuilder.CreateIndex(
                name: "IX_Komentarze_UzytkownikId",
                table: "Komentarze",
                column: "UzytkownikId");

            migrationBuilder.AddForeignKey(
                name: "FK_Komentarze_AspNetUsers_UzytkownikId",
                table: "Komentarze",
                column: "UzytkownikId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Oceny_AspNetUsers_UzytkownikId",
                table: "Oceny",
                column: "UzytkownikId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ZasobyCyfrowe_AspNetUsers_UzytkownikId",
                table: "ZasobyCyfrowe",
                column: "UzytkownikId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Komentarze_AspNetUsers_UzytkownikId",
                table: "Komentarze");

            migrationBuilder.DropForeignKey(
                name: "FK_Oceny_AspNetUsers_UzytkownikId",
                table: "Oceny");

            migrationBuilder.DropForeignKey(
                name: "FK_ZasobyCyfrowe_AspNetUsers_UzytkownikId",
                table: "ZasobyCyfrowe");

            migrationBuilder.DropIndex(
                name: "IX_ZasobyCyfrowe_UzytkownikId",
                table: "ZasobyCyfrowe");

            migrationBuilder.DropIndex(
                name: "IX_Oceny_UzytkownikId",
                table: "Oceny");

            migrationBuilder.DropIndex(
                name: "IX_Komentarze_UzytkownikId",
                table: "Komentarze");

            migrationBuilder.DropColumn(
                name: "Pseudonim",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<string>(
                name: "UzytkownikId",
                table: "ZasobyCyfrowe",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "UzytkownikId",
                table: "Oceny",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "UzytkownikId",
                table: "Komentarze",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
