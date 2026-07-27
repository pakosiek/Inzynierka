using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inzynierka.Migrations
{
    /// <inheritdoc />
    public partial class InitialPostgreSQL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Pseudonim = table.Column<string>(type: "text", nullable: false),
                    SciezkaAwatara = table.Column<string>(type: "text", nullable: true),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kategorie",
                columns: table => new
                {
                    KategoriaId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nazwa = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategorie", x => x.KategoriaId);
                });

            migrationBuilder.CreateTable(
                name: "Postacie",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ImieINazwisko = table.Column<string>(type: "text", nullable: false),
                    Opis = table.Column<string>(type: "text", nullable: true),
                    SciezkaZdjecia = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Postacie", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CechyKategorii",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nazwa = table.Column<string>(type: "text", nullable: false),
                    DozwoloneWartosci = table.Column<string>(type: "text", nullable: true),
                    KategoriaId = table.Column<int>(type: "integer", nullable: false)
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
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nazwa = table.Column<string>(type: "text", nullable: false),
                    KategoriaId = table.Column<int>(type: "integer", nullable: false)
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
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Tytul = table.Column<string>(type: "text", nullable: false),
                    TytulyAlternatywne = table.Column<string>(type: "text", nullable: true),
                    Opis = table.Column<string>(type: "text", nullable: false),
                    SciezkaOkladki = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    KategoriaId = table.Column<int>(type: "integer", nullable: false),
                    UzytkownikId = table.Column<string>(type: "text", nullable: false),
                    ZasobNadrzednyId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZasobyCyfrowe", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ZasobyCyfrowe_AspNetUsers_UzytkownikId",
                        column: x => x.UzytkownikId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CechaKategoriiId = table.Column<int>(type: "integer", nullable: false),
                    ZasobCyfrowyId = table.Column<int>(type: "integer", nullable: false),
                    Wartosc = table.Column<string>(type: "text", nullable: false)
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
                name: "EdycjeZasobow",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ZasobCyfrowyId = table.Column<int>(type: "integer", nullable: false),
                    UzytkownikId = table.Column<string>(type: "text", nullable: false),
                    ProponowanyOpis = table.Column<string>(type: "text", nullable: true),
                    ProponowanePostacieIds = table.Column<string>(type: "text", nullable: true),
                    ProponowaneCechyJson = table.Column<string>(type: "text", nullable: true),
                    ProponowanyTytul = table.Column<string>(type: "text", nullable: true),
                    ProponowaneTytulyAlternatywne = table.Column<string>(type: "text", nullable: true),
                    ProponowanaSciezkaOkladki = table.Column<string>(type: "text", nullable: true),
                    ProponowaneGatunkiIds = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    PowodOdrzucenia = table.Column<string>(type: "text", nullable: true),
                    DataZgloszenia = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "GatunkiZasobow",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ZasobCyfrowyId = table.Column<int>(type: "integer", nullable: false),
                    GatunekId = table.Column<int>(type: "integer", nullable: false)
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
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Tresc = table.Column<string>(type: "text", nullable: false),
                    DataDodania = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ZasobCyfrowyId = table.Column<int>(type: "integer", nullable: false),
                    UzytkownikId = table.Column<string>(type: "text", nullable: false),
                    KomentarzNadrzednyId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Komentarze", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Komentarze_AspNetUsers_UzytkownikId",
                        column: x => x.UzytkownikId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Url = table.Column<string>(type: "text", nullable: false),
                    Opis = table.Column<string>(type: "text", nullable: false),
                    ZasobCyfrowyId = table.Column<int>(type: "integer", nullable: false)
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
                name: "PostacieZasobow",
                columns: table => new
                {
                    ZasobCyfrowyId = table.Column<int>(type: "integer", nullable: false),
                    PostacId = table.Column<int>(type: "integer", nullable: false),
                    Rola = table.Column<string>(type: "text", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "SlowaKluczowe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Slowo = table.Column<string>(type: "text", nullable: false),
                    ZasobCyfrowyId = table.Column<int>(type: "integer", nullable: false)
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
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Powod = table.Column<string>(type: "text", nullable: false),
                    CzyRozpatrzone = table.Column<bool>(type: "boolean", nullable: false),
                    ZasobCyfrowyId = table.Column<int>(type: "integer", nullable: false),
                    UzytkownikId = table.Column<string>(type: "text", nullable: false)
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
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Wartosc = table.Column<int>(type: "integer", nullable: false),
                    DataWystawienia = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ZasobCyfrowyId = table.Column<int>(type: "integer", nullable: false),
                    UzytkownikId = table.Column<string>(type: "text", nullable: false),
                    KomentarzId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Oceny", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Oceny_AspNetUsers_UzytkownikId",
                        column: x => x.UzytkownikId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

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
                name: "IX_EdycjeZasobow_UzytkownikId",
                table: "EdycjeZasobow",
                column: "UzytkownikId");

            migrationBuilder.CreateIndex(
                name: "IX_EdycjeZasobow_ZasobCyfrowyId",
                table: "EdycjeZasobow",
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
                name: "IX_Komentarze_UzytkownikId",
                table: "Komentarze",
                column: "UzytkownikId");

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
                name: "IX_Oceny_UzytkownikId",
                table: "Oceny",
                column: "UzytkownikId");

            migrationBuilder.CreateIndex(
                name: "IX_Oceny_ZasobCyfrowyId",
                table: "Oceny",
                column: "ZasobCyfrowyId");

            migrationBuilder.CreateIndex(
                name: "IX_PostacieZasobow_PostacId",
                table: "PostacieZasobow",
                column: "PostacId");

            migrationBuilder.CreateIndex(
                name: "IX_SlowaKluczowe_ZasobCyfrowyId",
                table: "SlowaKluczowe",
                column: "ZasobCyfrowyId");

            migrationBuilder.CreateIndex(
                name: "IX_ZasobyCyfrowe_KategoriaId",
                table: "ZasobyCyfrowe",
                column: "KategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_ZasobyCyfrowe_UzytkownikId",
                table: "ZasobyCyfrowe",
                column: "UzytkownikId");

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
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "CechyZasobow");

            migrationBuilder.DropTable(
                name: "EdycjeZasobow");

            migrationBuilder.DropTable(
                name: "GatunkiZasobow");

            migrationBuilder.DropTable(
                name: "Linki");

            migrationBuilder.DropTable(
                name: "Oceny");

            migrationBuilder.DropTable(
                name: "PostacieZasobow");

            migrationBuilder.DropTable(
                name: "SlowaKluczowe");

            migrationBuilder.DropTable(
                name: "ZgloszeniaNaduzycia");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "CechyKategorii");

            migrationBuilder.DropTable(
                name: "Gatunki");

            migrationBuilder.DropTable(
                name: "Komentarze");

            migrationBuilder.DropTable(
                name: "Postacie");

            migrationBuilder.DropTable(
                name: "ZasobyCyfrowe");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Kategorie");
        }
    }
}
