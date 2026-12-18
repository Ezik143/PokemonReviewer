using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonReviewAPI.Data;
using PokemonReviewAPI.IntegrationTests.Fixtures;
using PokemonReviewAPI.IntegrationTests.TestData;
using PokemonReviewAPI.Models.Entities;
using PokemonReviewAPI.repository;

namespace PokemonReviewAPI.IntegrationTests.Persistence;

[Collection(IntegrationCollection.Name)]
public class ReviewerRepositoryTests : IntegrationTestBase
{
    public ReviewerRepositoryTests(PostgresFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public void GetReviewsByReviewer_FiltersByReviewerId()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        var misty = SeedData.AddReviewer(context, "Misty");
        var brock = SeedData.AddReviewer(context, "Brock");
        SeedData.AddReview(context, pokemon, misty);
        SeedData.AddReview(context, pokemon, misty);
        SeedData.AddReview(context, pokemon, brock);
        var repository = new ReviewerRepository(context);

        var reviews = repository.GetReviewsByReviewer(misty.Id);

        Assert.Equal(2, reviews.Count);
        Assert.All(reviews, r => Assert.Equal(misty.Id, r.ReviewerId));
    }

    [Fact]
    public void GetReviewer_WhenUnknown_ReturnsNull()
    {
        // Pinned current behaviour: interface promises a non-nullable Reviewer,
        // but FirstOrDefault can return null.
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var repository = new ReviewerRepository(context);

        Assert.Null(repository.GetReviewer(999));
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
        var repository = new ReviewerRepository(context);

        Assert.Equal(2, repository.GetReviews().Count);
    }

    [Fact]
    public void CreateReviewer_Persists()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var repository = new ReviewerRepository(context);

        var saved = repository.CreateReviewer(new Reviewer { FirstName = "Tracey", LastName = "Sketchit" });

        Assert.True(saved);
        Assert.Equal("Tracey", context.Reviewers.Single().FirstName);
    }

    [Fact]
    public void UpdateReviewer_PersistsChanges()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var reviewer = SeedData.AddReviewer(context, "Old");
        var repository = new ReviewerRepository(context);

        reviewer.FirstName = "New";
        var saved = repository.UpdateReviewer(reviewer);

        Assert.True(saved);
        context.ChangeTracker.Clear();
        Assert.Equal("New", context.Reviewers.Single().FirstName);
    }

    [Fact]
    public void DeleteReviewer_RemovesRow()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var reviewer = SeedData.AddReviewer(context);
        var repository = new ReviewerRepository(context);

        var deleted = repository.DeleteReviewer(reviewer);

        Assert.True(deleted);
        context.ChangeTracker.Clear();
        Assert.Empty(context.Reviewers.ToList());
    }

    [Fact]
    public void ReviewerExist_ReflectsDatabaseState()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var reviewer = SeedData.AddReviewer(context);
        var repository = new ReviewerRepository(context);

        Assert.True(repository.ReviewerExist(reviewer.Id));
        Assert.False(repository.ReviewerExist(reviewer.Id + 100));
    }
}
