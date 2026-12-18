using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonReviewAPI.Data;
using PokemonReviewAPI.IntegrationTests.Fixtures;
using PokemonReviewAPI.IntegrationTests.TestData;
using PokemonReviewAPI.Models.Entities;
using PokemonReviewAPI.repository;

namespace PokemonReviewAPI.IntegrationTests.Persistence;

[Collection(IntegrationCollection.Name)]
public class PokemonRepositoryTests : IntegrationTestBase
{
    public PokemonRepositoryTests(PostgresFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public void CreatePokemon_WithExistingCategory_InsertsPokemonAndJoinRow()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var category = SeedData.AddCategory(context);
        var repository = new PokemonRepository(context);

        var saved = repository.CreatePokemon(category.Id, new Pokemon { Name = "Eevee" });

        Assert.True(saved);
        var pokemon = Assert.Single(context.Pokemons.ToList());
        Assert.Equal("Eevee", pokemon.Name);
        var join = Assert.Single(context.PokemonCategories.ToList());
        Assert.Equal(pokemon.Id, join.PokemonId);
        Assert.Equal(category.Id, join.CategoryId);
    }

    [Fact]
    public void CreatePokemon_WithMissingCategory_ThrowsAndInsertsNothing()
    {
        // Pinned current behaviour: the repository throws a generic Exception and the
        // controller turns that into HTTP 500. Candidate bug - desired behaviour is 404.
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var repository = new PokemonRepository(context);

        var exception = Assert.Throws<Exception>(() =>
            repository.CreatePokemon(999, new Pokemon { Name = "Eevee" }));

        Assert.Equal("category not found", exception.Message);
        Assert.Empty(context.Pokemons.ToList());
        Assert.Empty(context.PokemonCategories.ToList());
    }

    [Fact]
    public void GetPokemonById_WhenUnknown_ReturnsNull()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var repository = new PokemonRepository(context);

        var result = repository.GetPokemonById(12345);

        Assert.Null(result);
    }

    [Fact]
    public void GetPokemonByName_IsCaseSensitive()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        SeedData.AddPokemon(context, "Pikachu");
        var repository = new PokemonRepository(context);

        Assert.Null(repository.GetPokemonByName("pikachu"));
        Assert.NotNull(repository.GetPokemonByName("Pikachu"));
    }

    [Fact]
    public void GetPokemonRating_WithReviews_ReturnsRoundedAverage()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        var reviewer = SeedData.AddReviewer(context);
        SeedData.AddReview(context, pokemon, reviewer, rating: 8m);
        SeedData.AddReview(context, pokemon, reviewer, rating: 9m);
        var repository = new PokemonRepository(context);

        var rating = repository.GetPokemonRating(pokemon.Id);

        Assert.Equal(8.5m, rating);
    }

    [Fact]
    public void GetPokemonRating_RoundsToSingleDecimal()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        var reviewer = SeedData.AddReviewer(context);
        SeedData.AddReview(context, pokemon, reviewer, rating: 8m);
        SeedData.AddReview(context, pokemon, reviewer, rating: 8m);
        SeedData.AddReview(context, pokemon, reviewer, rating: 9m);
        var repository = new PokemonRepository(context);

        var rating = repository.GetPokemonRating(pokemon.Id);

        Assert.Equal(8.3m, rating); // 25 / 3 = 8.333... rounded to one decimal
    }

    [Fact]
    public void GetPokemonRating_WithoutReviews_Throws()
    {
        // Pinned current behaviour (candidate bug): Average() over an empty set fails,
        // so GET /api/Pokemon/{id}/rating returns 500 for a Pokemon without reviews.
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        var repository = new PokemonRepository(context);

        Assert.Throws<InvalidOperationException>(() => repository.GetPokemonRating(pokemon.Id));
    }

    [Fact]
    public void GetPage_ReturnsOrderedSliceAndTotalCount()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        for (var i = 0; i < 5; i++)
        {
            SeedData.AddPokemon(context, $"Pokemon{i}");
        }
        var repository = new PokemonRepository(context);

        var page = repository.GetPage(page: 2, pageSize: 2);

        Assert.Equal(5, page.TotalCount);
        Assert.Equal(new[] { 3, 4 }, page.Items.Select(p => p.Id));
    }

    [Fact]
    public void GetPage_BeyondLastPage_ReturnsEmptyItemsButTotalCount()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        SeedData.AddPokemon(context, "Pikachu");
        var repository = new PokemonRepository(context);

        var page = repository.GetPage(page: 10, pageSize: 10);

        Assert.Empty(page.Items);
        Assert.Equal(1, page.TotalCount);
    }

    [Fact]
    public void UpdatePokemon_PersistsChanges()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context, "Old");
        var repository = new PokemonRepository(context);

        pokemon.Name = "New";
        var saved = repository.UpdatePokemon(pokemon);

        Assert.True(saved);
        context.ChangeTracker.Clear();
        Assert.Equal("New", context.Pokemons.Single().Name);
    }

    [Fact]
    public void DeletePokemon_RemovesRow()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context, "Eevee");
        var repository = new PokemonRepository(context);

        var deleted = repository.DeletePokemon(pokemon);

        Assert.True(deleted);
        context.ChangeTracker.Clear();
        Assert.Empty(context.Pokemons.ToList());
    }

    [Fact]
    public void PokemonExist_ReflectsDatabaseState()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        var repository = new PokemonRepository(context);

        Assert.True(repository.PokemonExist(pokemon.Id));
        Assert.False(repository.PokemonExist(pokemon.Id + 100));
    }
}
