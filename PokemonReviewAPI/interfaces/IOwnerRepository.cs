using PokemonReviewAPI.Models.Common;
using PokemonReviewAPI.Models.Entities;

namespace PokemonReviewAPI.interfaces;

public interface IOwnerRepository
{
    PagedResult<Owner> GetPage(int page = 1, int pageSize = 10);
    Owner GetOwnerById(int ownerId);
    ICollection<Owner> GetOwnersofPokemon(int pokeId);
    ICollection<Pokemon> GetPokemonByOwner(int ownerId);
    bool OwnerExist(int ownerId);
    bool CreateOwner(Owner owner);
    bool UpdateOwner(Owner owner);
    bool DeleteOwner(Owner owner);
    bool Save();
}
