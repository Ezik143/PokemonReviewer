using PokemonReviewAPI.Models.Common;
using PokemonReviewAPI.Models.Entities;

namespace PokemonReviewAPI.interfaces
{
    public interface IPokemonRepository
    {
        PagedResult<Pokemon> GetPage(int page = 1, int pageSize = 10);
        ICollection<Pokemon> GetPokemons();
        Pokemon? GetPokemonById(int id);
        Pokemon? GetPokemonByName(string name);
        decimal GetPokemonRating(int pokeId);
        bool PokemonExist(int pokeId);
        bool CategoryExist(int categoryId);
        bool CreatePokemon(int categoryId, Pokemon pokemon);
        bool UpdatePokemon(Pokemon pokemon);
        bool DeletePokemon(Pokemon pokemon);
        bool Save();
    }
}