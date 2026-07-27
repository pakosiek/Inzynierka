using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inzynierka.Data.Migrations
{
    /// <inheritdoc />
    public partial class DodaniePostaci : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Postacie",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImieINazwisko = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SciezkaZdjecia = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Postacie", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PostacieZasobow",
                columns: table => new
                {
                    ZasobCyfrowyId = table.Column<int>(type: "int", nullable: false),
                    PostacId = table.Column<int>(type: "int", nullable: false),
                    Rola = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostacieZasobow", x => new { x.ZasobCyfrowyId, x.PostacId });
                    table.ForeignKey(
                        name: "FK_PostacieZasobow_Postacie_PostacId",
                        column: x => x.PostacId,
                        principalTable: "Postacie",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PostacieZasobow_ZasobyCyfrowe_ZasobCyfrowyId",
                        column: x => x.ZasobCyfrowyId,
                        principalTable: "ZasobyCyfrowe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PostacieZasobow_PostacId",
                table: "PostacieZasobow",
                column: "PostacId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PostacieZasobow");

            migrationBuilder.DropTable(
                name: "Postacie");
        }
    }
}
