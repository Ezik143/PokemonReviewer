using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonReviewAPI.Data;
using PokemonReviewAPI.IntegrationTests.Fixtures;
using PokemonReviewAPI.IntegrationTests.TestData;
using PokemonReviewAPI.Models.Entities;
using PokemonReviewAPI.repository;

namespace PokemonReviewAPI.IntegrationTests.Persistence;

[Collection(IntegrationCollection.Name)]
public class ReviewRepositoryTests : IntegrationTestBase
{
    public ReviewRepositoryTests(PostgresFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public void CreateReviews_PersistsWithForeignKeys()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        var reviewer = SeedData.AddReviewer(context);
        var repository = new ReviewRepository(context);

        var saved = repository.CreateReviews(new Review
        {
            Rating = 7.5m,
            Title = "Nice",
            PokemonId = pokemon.Id,
            ReviewerId = reviewer.Id,
        });

        Assert.True(saved);
        var review = Assert.Single(context.Reviews.ToList());
        Assert.Equal(pokemon.Id, review.PokemonId);
        Assert.Equal(reviewer.Id, review.ReviewerId);
        Assert.Equal(7.5m, review.Rating);
    }

    [Fact]
    public void GetReviews_ReturnsAllRows()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        var reviewer = SeedData.AddReviewer(context);
        SeedData.AddReview(context, pokemon, reviewer);
        SeedData.AddReview(context, pokemon, reviewer);
        var repository = new ReviewRepository(context);

        var reviews = repository.GetReviews();

        Assert.Equal(2, reviews.Count);
    }

    [Fact]
    public void GetReviewOfPokemon_FiltersByPokemonId()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pikachu = SeedData.AddPokemon(context, "Pikachu");
        var eevee = SeedData.AddPokemon(context, "Eevee");
        var reviewer = SeedData.AddReviewer(context);
        SeedData.AddReview(context, pikachu, reviewer);
        SeedData.AddReview(context, pikachu, reviewer);
        SeedData.AddReview(context, eevee, reviewer);
        var repository = new ReviewRepository(context);

        var reviews = repository.GetReviewOfPokemon(pikachu.Id);

        Assert.Equal(2, reviews.Count);
        Assert.All(reviews, r => Assert.Equal(pikachu.Id, r.PokemonId));
    }

    [Fact]
    public void GetReview_WhenUnknown_ReturnsNull()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var repository = new ReviewRepository(context);

        var review = repository.GetReview(999);

        Assert.Null(review);
    }

    [Fact]
    public void ReviewExist_ReflectsDatabaseState()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        var reviewer = SeedData.AddReviewer(context);
        var review = SeedData.AddReview(context, pokemon, reviewer);
        var repository = new ReviewRepository(context);

        Assert.True(repository.ReviewExist(review.Id));
        Assert.False(repository.ReviewExist(review.Id + 100));
    }

    [Fact]
    public void UpdateReview_PersistsChanges()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        var reviewer = SeedData.AddReviewer(context);
        var review = SeedData.AddReview(context, pokemon, reviewer, rating: 5m);
        var repository = new ReviewRepository(context);

        review.Rating = 9m;
        var saved = repository.UpdateReview(review);

        Assert.True(saved);
        context.ChangeTracker.Clear();
        Assert.Equal(9m, context.Reviews.Single().Rating);
    }

    [Fact]
    public void DeleteReview_RemovesRow()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        var reviewer = SeedData.AddReviewer(context);
        var review = SeedData.AddReview(context, pokemon, reviewer);
        var repository = new ReviewRepository(context);

        var deleted = repository.DeleteReview(review);

        Assert.True(deleted);
        context.ChangeTracker.Clear();
        Assert.Empty(context.Reviews.ToList());
    }
}
