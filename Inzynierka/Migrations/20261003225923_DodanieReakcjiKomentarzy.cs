using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inzynierka.Migrations
{
    /// <inheritdoc />
    public partial class DodanieReakcjiKomentarzy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReakcjeKomentarzy",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    KomentarzId = table.Column<int>(type: "integer", nullable: false),
                    UzytkownikId = table.Column<string>(type: "text", nullable: false),
                    CzyPozytywna = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReakcjeKomentarzy", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReakcjeKomentarzy_AspNetUsers_UzytkownikId",
                        column: x => x.UzytkownikId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReakcjeKomentarzy_Komentarze_KomentarzId",
                        column: x => x.KomentarzId,
                        principalTable: "Komentarze",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReakcjeKomentarzy_KomentarzId",
                table: "ReakcjeKomentarzy",
                column: "KomentarzId");

            migrationBuilder.CreateIndex(
                name: "IX_ReakcjeKomentarzy_UzytkownikId",
                table: "ReakcjeKomentarzy",
                column: "UzytkownikId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReakcjeKomentarzy");
        }
    }
}
