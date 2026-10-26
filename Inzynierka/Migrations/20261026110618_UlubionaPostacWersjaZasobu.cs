using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inzynierka.Migrations
{
    /// <inheritdoc />
    public partial class UlubionaPostacWersjaZasobu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UlubionePostacie_UzytkownikId",
                table: "UlubionePostacie");

            migrationBuilder.AddColumn<int>(
                name: "ZasobCyfrowyId",
                table: "UlubionePostacie",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE "UlubionePostacie" AS ulubione
                SET "ZasobCyfrowyId" = (
                    SELECT przypisanie."ZasobCyfrowyId"
                    FROM "PostacieZasobow" AS przypisanie
                    INNER JOIN "ZasobyCyfrowe" AS zasob
                        ON zasob."Id" = przypisanie."ZasobCyfrowyId"
                    WHERE przypisanie."PostacId" = ulubione."PostacId"
                        AND przypisanie."StatusPrzypisania" = 1
                        AND przypisanie."CzyOczekujeNaUsuniecie" = FALSE
                        AND zasob."Status" = 1
                    ORDER BY zasob."KategoriaId", zasob."Id"
                    LIMIT 1
                )
                WHERE ulubione."ZasobCyfrowyId" IS NULL;

                """);

            migrationBuilder.CreateIndex(
                name: "IX_UlubionePostacie_UzytkownikId_PostacId_ZasobCyfrowyId",
                table: "UlubionePostacie",
                columns: new[] { "UzytkownikId", "PostacId", "ZasobCyfrowyId" });

            migrationBuilder.CreateIndex(
                name: "IX_UlubionePostacie_ZasobCyfrowyId_PostacId",
                table: "UlubionePostacie",
                columns: new[] { "ZasobCyfrowyId", "PostacId" });

            migrationBuilder.AddForeignKey(
                name: "FK_UlubionePostacie_PostacieZasobow_ZasobCyfrowyId_PostacId",
                table: "UlubionePostacie",
                columns: new[] { "ZasobCyfrowyId", "PostacId" },
                principalTable: "PostacieZasobow",
                principalColumns: new[] { "ZasobCyfrowyId", "PostacId" },
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UlubionePostacie_PostacieZasobow_ZasobCyfrowyId_PostacId",
                table: "UlubionePostacie");

            migrationBuilder.DropIndex(
                name: "IX_UlubionePostacie_UzytkownikId_PostacId_ZasobCyfrowyId",
                table: "UlubionePostacie");

            migrationBuilder.DropIndex(
                name: "IX_UlubionePostacie_ZasobCyfrowyId_PostacId",
                table: "UlubionePostacie");

            migrationBuilder.DropColumn(
                name: "ZasobCyfrowyId",
                table: "UlubionePostacie");

            migrationBuilder.CreateIndex(
                name: "IX_UlubionePostacie_UzytkownikId",
                table: "UlubionePostacie",
                column: "UzytkownikId");
        }
    }
}
