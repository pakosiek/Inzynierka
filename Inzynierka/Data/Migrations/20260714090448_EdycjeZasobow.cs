using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inzynierka.Data.Migrations
{
    /// <inheritdoc />
    public partial class EdycjeZasobow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EdycjeZasobow",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ZasobCyfrowyId = table.Column<int>(type: "int", nullable: false),
                    UzytkownikId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProponowanyOpis = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProponowanePostacieIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PowodOdrzucenia = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataZgloszenia = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EdycjeZasobow", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EdycjeZasobow_AspNetUsers_UzytkownikId",
                        column: x => x.UzytkownikId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EdycjeZasobow_ZasobyCyfrowe_ZasobCyfrowyId",
                        column: x => x.ZasobCyfrowyId,
                        principalTable: "ZasobyCyfrowe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EdycjeZasobow_UzytkownikId",
                table: "EdycjeZasobow",
                column: "UzytkownikId");

            migrationBuilder.CreateIndex(
                name: "IX_EdycjeZasobow_ZasobCyfrowyId",
                table: "EdycjeZasobow",
                column: "ZasobCyfrowyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EdycjeZasobow");
        }
    }
}
