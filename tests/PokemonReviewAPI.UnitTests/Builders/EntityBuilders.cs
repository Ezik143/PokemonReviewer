using PokemonReviewAPI.Models.Entities;

namespace PokemonReviewAPI.UnitTests.Builders;

/// <summary>
/// Small factory helpers that keep test data explicit and readable.
/// Every value has a sensible default so a test only states what it cares about.
/// </summary>
internal static class EntityBuilders
{
    public static Pokemon Pokemon(int id = 1, string name = "Pikachu", string picture = "pikachu.png") =>
        new() { Id = id, Name = name, Picture = picture };

    public static Category Category(int id = 1, string name = "Electric") =>
        new() { Id = id, Name = name };

    public static Country Country(int id = 1, string name = "Japan") =>
        new() { Id = id, Name = name };

    public static Owner Owner(
        int id = 1,
        string firstName = "Ash",
        string lastName = "Ketchum",
        string gym = "Pallet Town",
        int countryId = 1) =>
        new()
        {
            Id = id,
            FirstName = firstName,
            LastName = lastName,
            Gym = gym,
            CountryId = countryId,
        };

    public static Reviewer Reviewer(int id = 1, string firstName = "Misty", string lastName = "Waterflower") =>
        new() { Id = id, FirstName = firstName, LastName = lastName };

    public static Review Review(
        int id = 1,
        int pokemonId = 1,
        int reviewerId = 1,
        decimal rating = 8m,
        string title = "Solid") =>
        new()
        {
            Id = id,
            Rating = rating,
            Title = title,
            PokemonId = pokemonId,
            ReviewerId = reviewerId,
        };
}
