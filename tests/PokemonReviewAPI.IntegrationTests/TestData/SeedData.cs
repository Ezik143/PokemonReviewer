using PokemonReviewAPI.Data;
using PokemonReviewAPI.Models.Entities;

namespace PokemonReviewAPI.IntegrationTests.TestData;

/// <summary>
/// Explicit, small seed helpers. Each helper saves immediately and returns the
/// entity with its database-generated id so tests can reference it.
/// </summary>
internal static class SeedData
{
    public static Country AddCountry(ApplicationDbContext context, string name = "Japan")
    {
        var country = new Country { Name = name };
        context.Countries.Add(country);
        context.SaveChanges();
        return country;
    }

    public static Category AddCategory(ApplicationDbContext context, string name = "Electric")
    {
        var category = new Category { Name = name };
        context.Categories.Add(category);
        context.SaveChanges();
        return category;
    }

    public static Owner AddOwner(
        ApplicationDbContext context,
        Country country,
        string firstName = "Ash",
        string lastName = "Ketchum",
        string gym = "Pallet Town")
    {
        var owner = new Owner
        {
            FirstName = firstName,
            LastName = lastName,
            Gym = gym,
            CountryId = country.Id,
            Country = country,
        };
        context.Owners.Add(owner);
        context.SaveChanges();
        return owner;
    }

    public static Pokemon AddPokemon(
        ApplicationDbContext context,
        string name = "Pikachu",
        string picture = "pikachu.png",
        Category? category = null,
        Owner? owner = null)
    {
        var pokemon = new Pokemon { Name = name, Picture = picture };

        if (category is not null)
        {
            pokemon.PokemonCategories.Add(new PokemonCategory { Pokemon = pokemon, Category = category });
        }

        if (owner is not null)
        {
            pokemon.PokemonOwners.Add(new PokemonOwner { Pokemon = pokemon, Owner = owner });
        }

        context.Pokemons.Add(pokemon);
        context.SaveChanges();
        return pokemon;
    }

    public static Reviewer AddReviewer(
        ApplicationDbContext context,
        string firstName = "Misty",
        string lastName = "Waterflower")
    {
        var reviewer = new Reviewer { FirstName = firstName, LastName = lastName };
        context.Reviewers.Add(reviewer);
        context.SaveChanges();
        return reviewer;
    }

    public static Review AddReview(
        ApplicationDbContext context,
        Pokemon pokemon,
        Reviewer reviewer,
        decimal rating = 8m,
        string title = "Solid")
    {
        var review = new Review
        {
            Rating = rating,
            Title = title,
            PokemonId = pokemon.Id,
            ReviewerId = reviewer.Id,
        };
        context.Reviews.Add(review);
        context.SaveChanges();
        return review;
    }
}
