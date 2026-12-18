using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonReviewAPI.Data;
using PokemonReviewAPI.IntegrationTests.Fixtures;
using PokemonReviewAPI.IntegrationTests.TestData;
using PokemonReviewAPI.Models.Entities;

namespace PokemonReviewAPI.IntegrationTests.Persistence;

/// <summary>
/// Verifies the relational rules that only a real database enforces: composite
/// primary keys, foreign keys, required columns and cascade deletes.
/// </summary>
[Collection(IntegrationCollection.Name)]
public class DbContextRelationshipTests : IntegrationTestBase
{
    public DbContextRelationshipTests(PostgresFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public void PokemonCategory_WithDuplicateCompositeKey_Throws()
    {
        using (var seedScope = CreateScope())
        {
            var seedContext = seedScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var category = SeedData.AddCategory(seedContext);
            SeedData.AddPokemon(seedContext, category: category);
        }

        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var existing = context.PokemonCategories.AsNoTracking().Single();
        context.PokemonCategories.Add(new PokemonCategory
        {
            PokemonId = existing.PokemonId,
            CategoryId = existing.CategoryId,
        });

        Assert.Throws<DbUpdateException>(() => context.SaveChanges());
    }

    [Fact]
    public void PokemonOwner_WithDuplicateCompositeKey_Throws()
    {
        using (var seedScope = CreateScope())
        {
            var seedContext = seedScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var country = SeedData.AddCountry(seedContext);
            var owner = SeedData.AddOwner(seedContext, country);
            SeedData.AddPokemon(seedContext, owner: owner);
        }

        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var existing = context.PokemonOwners.AsNoTracking().Single();
        context.PokemonOwners.Add(new PokemonOwner
        {
            PokemonId = existing.PokemonId,
            OwnerId = existing.OwnerId,
        });

        Assert.Throws<DbUpdateException>(() => context.SaveChanges());
    }

    [Fact]
    public void Review_WithUnknownForeignKeys_Throws()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.Reviews.Add(new Review
        {
            Rating = 5m,
            Text = "Orphan",
            PokemonId = 9999,
            ReviewerId = 9999,
        });

        Assert.Throws<DbUpdateException>(() => context.SaveChanges());
    }

    [Fact]
    public void Review_WithNullText_Throws()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        var reviewer = SeedData.AddReviewer(context);
        context.Reviews.Add(new Review
        {
            Rating = 5m,
            Text = null!,
            PokemonId = pokemon.Id,
            ReviewerId = reviewer.Id,
        });

        Assert.Throws<DbUpdateException>(() => context.SaveChanges());
    }

    [Fact]
    public async Task DeletingPokemon_CascadesReviewsAndJoinRows()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        var owner = SeedData.AddOwner(context, country);
        var category = SeedData.AddCategory(context);
        var reviewer = SeedData.AddReviewer(context);
        var pokemon = SeedData.AddPokemon(context, category: category, owner: owner);
        SeedData.AddReview(context, pokemon, reviewer);

        await context.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM \"Pokemons\" WHERE \"Id\" = {pokemon.Id}");
        context.ChangeTracker.Clear();

        Assert.Empty(context.Pokemons.ToList());
        Assert.Empty(context.Reviews.ToList());
        Assert.Empty(context.PokemonCategories.ToList());
        Assert.Empty(context.PokemonOwners.ToList());
        // Principals on the other side of the relationship survive.
        Assert.Single(context.Categories.ToList());
        Assert.Single(context.Owners.ToList());
    }

    [Fact]
    public async Task DeletingCountry_CascadesOwnersAndTheirJoinRows()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        var owner = SeedData.AddOwner(context, country);
        SeedData.AddPokemon(context, owner: owner);

        await context.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM \"Countries\" WHERE \"Id\" = {country.Id}");
        context.ChangeTracker.Clear();

        Assert.Empty(context.Countries.ToList());
        Assert.Empty(context.Owners.ToList());
        Assert.Empty(context.PokemonOwners.ToList());
        Assert.Single(context.Pokemons.ToList());
    }

    [Fact]
    public async Task Migrations_ApplyCleanly_AndModelHasNoPendingChanges()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        Assert.Empty(await context.Database.GetPendingMigrationsAsync());
        Assert.NotEmpty(await context.Database.GetAppliedMigrationsAsync());

        // The Reviews table now matches the entity: Text present, legacy Title gone,
        // Rating stored as numeric.
        var reviewColumns = await context.Database
            .SqlQueryRaw<string>("""SELECT column_name AS "Value" FROM information_schema.columns WHERE table_name = 'Reviews'""")
            .ToListAsync();
        Assert.Contains("Rating", reviewColumns);
        Assert.Contains("Text", reviewColumns);
        Assert.DoesNotContain("Title", reviewColumns);
    }
}
