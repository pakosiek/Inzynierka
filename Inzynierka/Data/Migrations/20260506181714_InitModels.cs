using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inzynierka.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kategorie",
                columns: table => new
                {
                    KategoriaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nazwa = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategorie", x => x.KategoriaId);
                });

            migrationBuilder.CreateTable(
                name: "CechyKategorii",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nazwa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KategoriaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CechyKategorii", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CechyKategorii_Kategorie_KategoriaId",
                        column: x => x.KategoriaId,
                        principalTable: "Kategorie",
                        principalColumn: "KategoriaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Gatunki",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nazwa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KategoriaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gatunki", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Gatunki_Kategorie_KategoriaId",
                        column: x => x.KategoriaId,
                        principalTable: "Kategorie",
                        principalColumn: "KategoriaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ZasobyCyfrowe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tytul = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    KategoriaId = table.Column<int>(type: "int", nullable: false),
                    UzytkownikId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ZasobNadrzednyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZasobyCyfrowe", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ZasobyCyfrowe_Kategorie_KategoriaId",
                        column: x => x.KategoriaId,
                        principalTable: "Kategorie",
                        principalColumn: "KategoriaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ZasobyCyfrowe_ZasobyCyfrowe_ZasobNadrzednyId",
                        column: x => x.ZasobNadrzednyId,
                        principalTable: "ZasobyCyfrowe",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CechyZasobow",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CechaKategoriiId = table.Column<int>(type: "int", nullable: false),
                    ZasobCyfrowyId = table.Column<int>(type: "int", nullable: false),
                    Wartosc = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CechyZasobow", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CechyZasobow_CechyKategorii_CechaKategoriiId",
                        column: x => x.CechaKategoriiId,
                        principalTable: "CechyKategorii",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CechyZasobow_ZasobyCyfrowe_ZasobCyfrowyId",
                        column: x => x.ZasobCyfrowyId,
                        principalTable: "ZasobyCyfrowe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GatunkiZasobow",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ZasobCyfrowyId = table.Column<int>(type: "int", nullable: false),
                    GatunekId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GatunkiZasobow", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GatunkiZasobow_Gatunki_GatunekId",
                        column: x => x.GatunekId,
                        principalTable: "Gatunki",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GatunkiZasobow_ZasobyCyfrowe_ZasobCyfrowyId",
                        column: x => x.ZasobCyfrowyId,
                        principalTable: "ZasobyCyfrowe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Komentarze",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tresc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataDodania = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ZasobCyfrowyId = table.Column<int>(type: "int", nullable: false),
                    UzytkownikId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KomentarzNadrzednyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Komentarze", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Komentarze_Komentarze_KomentarzNadrzednyId",
                        column: x => x.KomentarzNadrzednyId,
                        principalTable: "Komentarze",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Komentarze_ZasobyCyfrowe_ZasobCyfrowyId",
                        column: x => x.ZasobCyfrowyId,
                        principalTable: "ZasobyCyfrowe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Linki",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ZasobCyfrowyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Linki", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Linki_ZasobyCyfrowe_ZasobCyfrowyId",
                        column: x => x.ZasobCyfrowyId,
                        principalTable: "ZasobyCyfrowe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SlowaKluczowe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Slowo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ZasobCyfrowyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SlowaKluczowe", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SlowaKluczowe_ZasobyCyfrowe_ZasobCyfrowyId",
                        column: x => x.ZasobCyfrowyId,
                        principalTable: "ZasobyCyfrowe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ZgloszeniaNaduzycia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Powod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CzyRozpatrzone = table.Column<bool>(type: "bit", nullable: false),
                    ZasobCyfrowyId = table.Column<int>(type: "int", nullable: false),
                    UzytkownikId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZgloszeniaNaduzycia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ZgloszeniaNaduzycia_AspNetUsers_UzytkownikId",
                        column: x => x.UzytkownikId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ZgloszeniaNaduzycia_ZasobyCyfrowe_ZasobCyfrowyId",
                        column: x => x.ZasobCyfrowyId,
                        principalTable: "ZasobyCyfrowe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Oceny",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Wartosc = table.Column<int>(type: "int", nullable: false),
                    ZasobCyfrowyId = table.Column<int>(type: "int", nullable: false),
                    UzytkownikId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KomentarzId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Oceny", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Oceny_Komentarze_KomentarzId",
                        column: x => x.KomentarzId,
                        principalTable: "Komentarze",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Oceny_ZasobyCyfrowe_ZasobCyfrowyId",
                        column: x => x.ZasobCyfrowyId,
                        principalTable: "ZasobyCyfrowe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CechyKategorii_KategoriaId",
                table: "CechyKategorii",
                column: "KategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_CechyZasobow_CechaKategoriiId",
                table: "CechyZasobow",
                column: "CechaKategoriiId");

            migrationBuilder.CreateIndex(
                name: "IX_CechyZasobow_ZasobCyfrowyId",
                table: "CechyZasobow",
                column: "ZasobCyfrowyId");

            migrationBuilder.CreateIndex(
                name: "IX_Gatunki_KategoriaId",
                table: "Gatunki",
                column: "KategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_GatunkiZasobow_GatunekId",
                table: "GatunkiZasobow",
                column: "GatunekId");

            migrationBuilder.CreateIndex(
                name: "IX_GatunkiZasobow_ZasobCyfrowyId",
                table: "GatunkiZasobow",
                column: "ZasobCyfrowyId");

            migrationBuilder.CreateIndex(
                name: "IX_Komentarze_KomentarzNadrzednyId",
                table: "Komentarze",
                column: "KomentarzNadrzednyId");

            migrationBuilder.CreateIndex(
                name: "IX_Komentarze_ZasobCyfrowyId",
                table: "Komentarze",
                column: "ZasobCyfrowyId");

            migrationBuilder.CreateIndex(
                name: "IX_Linki_ZasobCyfrowyId",
                table: "Linki",
                column: "ZasobCyfrowyId");

            migrationBuilder.CreateIndex(
                name: "IX_Oceny_KomentarzId",
                table: "Oceny",
                column: "KomentarzId");

            migrationBuilder.CreateIndex(
                name: "IX_Oceny_ZasobCyfrowyId",
                table: "Oceny",
                column: "ZasobCyfrowyId");

            migrationBuilder.CreateIndex(
                name: "IX_SlowaKluczowe_ZasobCyfrowyId",
                table: "SlowaKluczowe",
                column: "ZasobCyfrowyId");

            migrationBuilder.CreateIndex(
                name: "IX_ZasobyCyfrowe_KategoriaId",
                table: "ZasobyCyfrowe",
                column: "KategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_ZasobyCyfrowe_ZasobNadrzednyId",
                table: "ZasobyCyfrowe",
                column: "ZasobNadrzednyId");

            migrationBuilder.CreateIndex(
                name: "IX_ZgloszeniaNaduzycia_UzytkownikId",
                table: "ZgloszeniaNaduzycia",
                column: "UzytkownikId");

            migrationBuilder.CreateIndex(
                name: "IX_ZgloszeniaNaduzycia_ZasobCyfrowyId",
                table: "ZgloszeniaNaduzycia",
                column: "ZasobCyfrowyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CechyZasobow");

            migrationBuilder.DropTable(
                name: "GatunkiZasobow");

            migrationBuilder.DropTable(
                name: "Linki");

            migrationBuilder.DropTable(
                name: "Oceny");

            migrationBuilder.DropTable(
                name: "SlowaKluczowe");

            migrationBuilder.DropTable(
                name: "ZgloszeniaNaduzycia");

            migrationBuilder.DropTable(
                name: "CechyKategorii");

            migrationBuilder.DropTable(
                name: "Gatunki");

            migrationBuilder.DropTable(
                name: "Komentarze");

            migrationBuilder.DropTable(
                name: "ZasobyCyfrowe");

            migrationBuilder.DropTable(
                name: "Kategorie");
        }
    }
}
