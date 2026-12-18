using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonReviewAPI.Data;
using PokemonReviewAPI.IntegrationTests.Fixtures;
using PokemonReviewAPI.IntegrationTests.TestData;
using PokemonReviewAPI.Models.Entities;
using PokemonReviewAPI.repository;

namespace PokemonReviewAPI.IntegrationTests.Persistence;

[Collection(IntegrationCollection.Name)]
public class CountryRepositoryTests : IntegrationTestBase
{
    public CountryRepositoryTests(PostgresFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public void GetCountryByOwner_ResolvesOwnerCountry()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var japan = SeedData.AddCountry(context, "Japan");
        SeedData.AddCountry(context, "America");
        var owner = SeedData.AddOwner(context, japan);
        var repository = new CountryRepository(context);

        var country = repository.GetCountryByOwner(owner.Id);

        Assert.NotNull(country);
        Assert.Equal(japan.Id, country!.Id);
    }

    [Fact]
    public void GetCountryByOwner_WhenOwnerUnknown_ReturnsNull()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        SeedData.AddCountry(context, "Japan");
        var repository = new CountryRepository(context);

        Assert.Null(repository.GetCountryByOwner(999));
    }

    [Fact]
    public void GetOwnersFromCountry_FiltersByCountryId()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var japan = SeedData.AddCountry(context, "Japan");
        var america = SeedData.AddCountry(context, "America");
        SeedData.AddOwner(context, japan, "Ash");
        SeedData.AddOwner(context, japan, "Misty");
        SeedData.AddOwner(context, america, "Brock");
        var repository = new CountryRepository(context);

        var owners = repository.GetOwnersFromCountry(japan.Id);

        Assert.Equal(2, owners.Count);
        Assert.All(owners, o => Assert.Equal(japan.Id, o.CountryId));
    }

    [Fact]
    public void CreateCountry_Persists()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var repository = new CountryRepository(context);

        var saved = repository.CreateCountry(new Country { Name = "Johto" });

        Assert.True(saved);
        Assert.Equal("Johto", context.Countries.Single().Name);
    }

    [Fact]
    public void GetCountry_WhenUnknown_ReturnsNull()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var repository = new CountryRepository(context);

        Assert.Null(repository.GetCountry(404));
    }

    [Fact]
    public void UpdateCountry_PersistsChanges()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context, "Old");
        var repository = new CountryRepository(context);

        country.Name = "New";
        var saved = repository.UpdateCountry(country);

        Assert.True(saved);
        context.ChangeTracker.Clear();
        Assert.Equal("New", context.Countries.Single().Name);
    }

    [Fact]
    public void DeleteCountry_RemovesRow()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        var repository = new CountryRepository(context);

        var deleted = repository.DeleteCountry(country);

        Assert.True(deleted);
        context.ChangeTracker.Clear();
        Assert.Empty(context.Countries.ToList());
    }
}
