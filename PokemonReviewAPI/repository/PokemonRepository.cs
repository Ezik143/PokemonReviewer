using Microsoft.EntityFrameworkCore;
using PokemonReviewAPI.Data;
using PokemonReviewAPI.interfaces;
using PokemonReviewAPI.Models.Common;
using PokemonReviewAPI.Models.Entities;

namespace PokemonReviewAPI.repository
{
    public class PokemonRepository : IPokemonRepository
    {
        private readonly ApplicationDbContext _context;
        public PokemonRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        public bool CreatePokemon(int categoryId, Pokemon pokemon)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == categoryId);
            if (category == null)
            {
                // Callers (the controller) check CategoryExist first and answer 404;
                // returning false here keeps a defensive path instead of a 500.
                return false;
            }
            var pokemonCategory = new PokemonCategory()
            {
                Category = category,
                Pokemon = pokemon
            };

            _context.Add(pokemonCategory);
            _context.Add(pokemon);
            return Save();
        }

        public bool UpdatePokemon(Pokemon pokemon)
        {
            _context.Update(pokemon);
            return Save();
        }

        public bool DeletePokemon(Pokemon pokemon)
        {
            _context.Remove(pokemon);
            return Save();
        }

        public Pokemon? GetPokemonById(int id)
        {
            var pokemon = _context.Pokemons
                .Where(p => p.Id == id)
                .FirstOrDefault();

            if (pokemon == null)
            {
                return null;
            }

            return pokemon;
        }

        public Pokemon? GetPokemonByName(string name)
        {
            var pokemon = _context.Pokemons
                .Where(p => p.Name == name)
                .FirstOrDefault();
            if (pokemon == null)
            {
                return null;
            }
            return pokemon;
        }

        public decimal GetPokemonRating(int pokeId)
        {
            var ratings = _context.Reviews
                        .Where(r => r.Pokemon.Id == pokeId)
                        .Select(r => (decimal)r.Rating)
                        .ToList();

            if (ratings.Count == 0)
            {
                return 0;
            }

            var rounded = Math.Round(ratings.Average(), 1);
            if (rounded <= 0)
            {
                return 0;
            }

            return rounded;
        }

        public ICollection<Pokemon> GetPokemons()
        {
            return _context.Pokemons.ToList();
        }

        public bool PokemonExist(int pokeId)
        {
            return _context.Pokemons.Any(p => p.Id == pokeId);
        }

        public bool CategoryExist(int categoryId)
        {
            return _context.Categories.Any(c => c.Id == categoryId);
        }

        public bool Save()
        {
            var saved = _context.SaveChanges();
            return saved > 0 ? true : false;
        }

        public PagedResult<Pokemon> GetPage(int page = 1, int pageSize = 10)
        {
            var query = _context.Pokemons
                .AsNoTracking()
                .OrderBy(p => p.Id);

            return new PagedResult<Pokemon>
            {
                Items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
                TotalCount = query.Count(),
            };
        }
    }
}
