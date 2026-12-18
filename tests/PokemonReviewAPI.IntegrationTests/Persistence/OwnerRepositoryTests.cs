using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonReviewAPI.Data;
using PokemonReviewAPI.IntegrationTests.Fixtures;
using PokemonReviewAPI.IntegrationTests.TestData;
using PokemonReviewAPI.Models.Entities;
using PokemonReviewAPI.repository;

namespace PokemonReviewAPI.IntegrationTests.Persistence;

[Collection(IntegrationCollection.Name)]
public class OwnerRepositoryTests : IntegrationTestBase
{
    public OwnerRepositoryTests(PostgresFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public void GetOwnersofPokemon_UsesJoinTable()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        var ash = SeedData.AddOwner(context, country, "Ash");
        var misty = SeedData.AddOwner(context, country, "Misty");
        var pikachu = SeedData.AddPokemon(context, "Pikachu", owner: ash);
        SeedData.AddPokemon(context, "Togepi", owner: misty);
        var repository = new OwnerRepository(context);

        var owners = repository.GetOwnersofPokemon(pikachu.Id);

        var owner = Assert.Single(owners);
        Assert.Equal(ash.Id, owner.Id);
    }

    [Fact]
    public void GetPokemonByOwner_UsesJoinTable()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        var ash = SeedData.AddOwner(context, country, "Ash");
        var misty = SeedData.AddOwner(context, country, "Misty");
        SeedData.AddPokemon(context, "Pikachu", owner: ash);
        SeedData.AddPokemon(context, "Charizard", owner: ash);
        SeedData.AddPokemon(context, "Togepi", owner: misty);
        var repository = new OwnerRepository(context);

        var pokemons = repository.GetPokemonByOwner(ash.Id);

        Assert.Equal(2, pokemons.Count);
        Assert.Equal(new[] { "Charizard", "Pikachu" }, pokemons.Select(p => p.Name).OrderBy(n => n));
    }

    [Fact]
    public void GetOwnerById_WhenUnknown_ThrowsException()
    {
        // Pinned current behaviour: this repository throws instead of returning null.
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var repository = new OwnerRepository(context);

        var exception = Assert.Throws<Exception>(() => repository.GetOwnerById(999));

        Assert.Equal("not found", exception.Message);
    }

    [Fact]
    public void GetOwnerById_WhenExists_ReturnsOwner()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        var owner = SeedData.AddOwner(context, country);
        var repository = new OwnerRepository(context);

        var result = repository.GetOwnerById(owner.Id);

        Assert.Equal(owner.Id, result.Id);
    }

    [Fact]
    public void GetPage_ReturnsOrderedSliceAndTotalCount()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        for (var i = 0; i < 5; i++)
        {
            SeedData.AddOwner(context, country, $"Owner{i}");
        }
        var repository = new OwnerRepository(context);

        var page = repository.GetPage(page: 2, pageSize: 2);

        Assert.Equal(5, page.TotalCount);
        Assert.Equal(new[] { 3, 4 }, page.Items.Select(o => o.Id));
    }

    [Fact]
    public void CreateOwner_Persists()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        var repository = new OwnerRepository(context);

        var saved = repository.CreateOwner(new Owner
        {
            FirstName = "Brock",
            LastName = "Harrison",
            Gym = "Pewter",
            CountryId = country.Id,
        });

        Assert.True(saved);
        Assert.Equal("Brock", context.Owners.Single().FirstName);
    }

    [Fact]
    public void UpdateOwner_PersistsChanges()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        var owner = SeedData.AddOwner(context, country, "Old");
        var repository = new OwnerRepository(context);

        owner.FirstName = "New";
        var saved = repository.UpdateOwner(owner);

        Assert.True(saved);
        context.ChangeTracker.Clear();
        Assert.Equal("New", context.Owners.Single().FirstName);
    }

    [Fact]
    public void DeleteOwner_RemovesRow()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        var owner = SeedData.AddOwner(context, country);
        var repository = new OwnerRepository(context);

        var deleted = repository.DeleteOwner(owner);

        Assert.True(deleted);
        context.ChangeTracker.Clear();
        Assert.Empty(context.Owners.ToList());
    }

    [Fact]
    public void OwnerExist_ReflectsDatabaseState()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        var owner = SeedData.AddOwner(context, country);
        var repository = new OwnerRepository(context);

        Assert.True(repository.OwnerExist(owner.Id));
        Assert.False(repository.OwnerExist(owner.Id + 100));
    }
}
