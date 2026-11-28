using PokemonReviewAPI.Models.Entities;

namespace PokemonReviewAPI.Data
{
    public class Seed
    {
        private readonly ApplicationDbContext dataContext;

        public Seed(ApplicationDbContext context)
        {
            this.dataContext = context;
        }

        private static readonly string[] CountryNames =
        {
            "Kanto", "Johto", "Hoenn", "Sinnoh", "Unova", "Kalos", "Alola", "Galar"
        };

        private static readonly string[] CategoryNames =
        {
            "Electric", "Water", "Grass", "Fire", "Bug", "Flying", "Poison", "Ground",
            "Normal", "Fairy", "Fighting", "Rock", "Ghost", "Dragon", "Steel", "Dark",
            "Ice", "Psychic"
        };

        private static readonly (string FirstName, string LastName, string Gym, string Country)[] Owners =
        {
            ("Brock", "Harrison", "Pewter Gym", "Kanto"),
            ("Misty", "Waterflower", "Cerulean Gym", "Kanto"),
            ("Lt.", "Surge", "Vermilion Gym", "Kanto"),
            ("Erika", "Hanada", "Celadon Gym", "Kanto"),
            ("Sabrina", "Natsume", "Saffron Gym", "Kanto"),
            ("Blaine", "Katsura", "Cinnabar Gym", "Kanto"),
            ("Giovanni", "Sakaki", "Viridian Gym", "Kanto"),
            ("Jasmine", "Mikan", "Olivine Gym", "Johto"),
            ("Clair", "Ibuki", "Blackthorn Gym", "Johto"),
            ("Wallace", "Mikuri", "Sootopolis Gym", "Hoenn"),
            ("Fantina", "LeFey", "Hearthome Gym", "Sinnoh"),
            ("Elesa", "Kamitsure", "Nimbasa Gym", "Unova"),
            ("Korrina", "Lucario", "Shalour Gym", "Kalos"),
            ("Mallow", "Aina", "Lush Jungle", "Alola"),
            ("Raihan", "Duraludon", "Hammerlocke Gym", "Galar")
        };

        private static readonly (string FirstName, string LastName)[] Reviewers =
        {
            ("Teddy", "Smith"),
            ("Taylor", "Jones"),
            ("Jessica", "McGregor"),
            ("Ash", "Ketchum"),
            ("Gary", "Oak"),
            ("Samuel", "Oak"),
            ("Dawn", "Berlitz"),
            ("Iris", "Dragon"),
            ("Cilan", "Cook"),
            ("Serena", "Yvonne"),
            ("Lillie", "Aether"),
            ("Hop", "Wooloo")
        };

        private static readonly (string Name, string Category)[] Pokemons =
        {
            ("Pikachu", "Electric"),
            ("Squirtle", "Water"),
            ("Venasuar", "Grass"),
            ("Charmander", "Fire"),
            ("Bulbasaur", "Grass"),
            ("Charizard", "Fire"),
            ("Blastoise", "Water"),
            ("Butterfree", "Bug"),
            ("Beedrill", "Bug"),
            ("Pidgeot", "Flying"),
            ("Arbok", "Poison"),
            ("Sandslash", "Ground"),
            ("Nidoking", "Poison"),
            ("Ninetales", "Fire"),
            ("Wigglytuff", "Fairy"),
            ("Golbat", "Poison"),
            ("Vileplume", "Grass"),
            ("Dugtrio", "Ground"),
            ("Persian", "Normal"),
            ("Golduck", "Water"),
            ("Machamp", "Fighting"),
            ("Golem", "Rock"),
            ("Rapidash", "Fire"),
            ("Slowbro", "Water"),
            ("Magneton", "Electric"),
            ("Gengar", "Ghost"),
            ("Onix", "Rock"),
            ("Marowak", "Ground"),
            ("Snorlax", "Normal"),
            ("Dragonite", "Dragon")
        };

        public void SeedDataContext()
        {
            SeedCountriesAndCategories();
            SeedOwners();
            SeedReviewers();
            SeedPokemons();
        }

        private void SeedCountriesAndCategories()
        {
            var existingCountries = dataContext.Countries
                .Select(c => c.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var countryName in CountryNames)
            {
                if (!existingCountries.Contains(countryName))
                {
                    dataContext.Countries.Add(new Country { Name = countryName });
                }
            }

            var existingCategories = dataContext.Categories
                .Select(c => c.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var categoryName in CategoryNames)
            {
                if (!existingCategories.Contains(categoryName))
                {
                    dataContext.Categories.Add(new Category { Name = categoryName });
                }
            }

            dataContext.SaveChanges();
        }

        private void SeedOwners()
        {
            var countryIds = dataContext.Countries
                .AsEnumerable()
                .GroupBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);

            var existingOwners = dataContext.Owners
                .Select(o => o.FirstName + " " + o.LastName)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var owner in Owners)
            {
                var fullName = $"{owner.FirstName} {owner.LastName}";

                if (existingOwners.Contains(fullName))
                {
                    continue;
                }

                dataContext.Owners.Add(new Owner
                {
                    FirstName = owner.FirstName,
                    LastName = owner.LastName,
                    Gym = owner.Gym,
                    CountryId = countryIds[owner.Country]
                });
            }

            dataContext.SaveChanges();
        }

        private void SeedReviewers()
        {
            var existingReviewers = dataContext.Reviewers
                .Select(r => r.FirstName + " " + r.LastName)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var reviewer in Reviewers)
            {
                var fullName = $"{reviewer.FirstName} {reviewer.LastName}";

                if (existingReviewers.Contains(fullName))
                {
                    continue;
                }

                dataContext.Reviewers.Add(new Reviewer
                {
                    FirstName = reviewer.FirstName,
                    LastName = reviewer.LastName
                });
            }

            dataContext.SaveChanges();
        }

        private void SeedPokemons()
        {
            var categoryIds = dataContext.Categories
                .AsEnumerable()
                .GroupBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);

            var ownerIds = dataContext.Owners
                .AsEnumerable()
                .GroupBy(o => o.FirstName + " " + o.LastName, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);

            var reviewerIds = dataContext.Reviewers
                .AsEnumerable()
                .GroupBy(r => r.FirstName + " " + r.LastName, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);

            var existingPokemons = dataContext.Pokemons
                .Select(p => p.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var reviewerPool = Reviewers
                .Select(r => reviewerIds[$"{r.FirstName} {r.LastName}"])
                .ToArray();

            var ownerPool = Owners
                .Select(o => ownerIds[$"{o.FirstName} {o.LastName}"])
                .ToArray();

            var index = 0;

            foreach (var pokemonSeed in Pokemons)
            {
                if (existingPokemons.Contains(pokemonSeed.Name))
                {
                    continue;
                }

                var pokemon = new Pokemon
                {
                    Name = pokemonSeed.Name,
                    BirthDate = new DateTime(1996, 1, 1).AddDays(index * 41),
                    PokemonCategories = new List<PokemonCategory>
                    {
                        new() { CategoryId = categoryIds[pokemonSeed.Category] }
                    },
                    PokemonOwners = new List<PokemonOwner>
                    {
                        new() { OwnerId = ownerPool[index % ownerPool.Length] }
                    },
                    Reviews = new List<Review>
                    {
                        new()
                        {
                            Title = pokemonSeed.Name,
                            Text = $"{pokemonSeed.Name} is an outstanding Pokemon with a great move set.",
                            Rating = 5,
                            ReviewerId = reviewerPool[index % reviewerPool.Length]
                        },
                        new()
                        {
                            Title = pokemonSeed.Name,
                            Text = $"{pokemonSeed.Name} has a solid design and is fun to use in battle.",
                            Rating = 4,
                            ReviewerId = reviewerPool[(index + 1) % reviewerPool.Length]
                        },
                        new()
                        {
                            Title = pokemonSeed.Name,
                            Text = $"{pokemonSeed.Name} could use a little more speed, but it is still worth training.",
                            Rating = index % 3 == 0 ? 2 : 3,
                            ReviewerId = reviewerPool[(index + 2) % reviewerPool.Length]
                        }
                    }
                };

                dataContext.Pokemons.Add(pokemon);
                index++;
            }

            dataContext.SaveChanges();
        }
    }
}
