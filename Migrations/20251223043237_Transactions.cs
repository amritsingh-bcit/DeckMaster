using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeckMaster.Migrations
{
    /// <inheritdoc />
    public partial class Transactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MOD",
                table: "Transactions",
                newName: "MOP");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MOP",
                table: "Transactions",
                newName: "MOD");
        }
    }
}
