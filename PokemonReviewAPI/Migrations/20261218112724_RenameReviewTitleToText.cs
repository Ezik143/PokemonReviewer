using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonReviewAPI.Migrations
{
    /// <inheritdoc />
    public partial class RenameReviewTitleToText : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Reviews",
                newName: "Text");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Text",
                table: "Reviews",
                newName: "Title");
        }
    }
}
