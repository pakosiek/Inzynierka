using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inzynierka.Data.Migrations
{
    /// <inheritdoc />
    public partial class DodanieTytulowAlternatywnych : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TytulyAlternatywne",
                table: "ZasobyCyfrowe",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TytulyAlternatywne",
                table: "ZasobyCyfrowe");
        }
    }
}
