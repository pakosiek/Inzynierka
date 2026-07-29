using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inzynierka.Migrations
{
    /// <inheritdoc />
    public partial class DodanieDoBazyDanychEdycjiPostaci : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EdycjePostaci",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PostacId = table.Column<int>(type: "integer", nullable: false),
                    UzytkownikId = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    DataZgloszenia = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ProponowaneImieINazwisko = table.Column<string>(type: "text", nullable: true),
                    ProponowanyOpis = table.Column<string>(type: "text", nullable: true),
                    ProponowanaSciezkaZdjecia = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EdycjePostaci", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EdycjePostaci_AspNetUsers_UzytkownikId",
                        column: x => x.UzytkownikId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EdycjePostaci_Postacie_PostacId",
                        column: x => x.PostacId,
                        principalTable: "Postacie",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EdycjePostaci_PostacId",
                table: "EdycjePostaci",
                column: "PostacId");

            migrationBuilder.CreateIndex(
                name: "IX_EdycjePostaci_UzytkownikId",
                table: "EdycjePostaci",
                column: "UzytkownikId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EdycjePostaci");
        }
    }
}
