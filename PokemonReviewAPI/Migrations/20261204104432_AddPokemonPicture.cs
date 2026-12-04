using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonReviewAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddPokemonPicture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Picture",
                table: "Pokemons",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Picture",
                table: "Pokemons");
        }
    }
}
