using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonReviewAPI.Data;
using PokemonReviewAPI.IntegrationTests.Fixtures;
using PokemonReviewAPI.IntegrationTests.TestData;
using PokemonReviewAPI.Models.Entities;
using PokemonReviewAPI.repository;

namespace PokemonReviewAPI.IntegrationTests.Persistence;

[Collection(IntegrationCollection.Name)]
public class CategoryRepositoryTests : IntegrationTestBase
{
    public CategoryRepositoryTests(PostgresFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public void CreateCategory_Persists()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var repository = new CategoryRepository(context);

        var saved = repository.CreateCategory(new Category { Name = "Grass" });

        Assert.True(saved);
        Assert.Equal("Grass", context.Categories.Single().Name);
    }

    [Fact]
    public void GetPokemonByCategory_ReturnsOnlyPokemonsOfThatCategory()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var electric = SeedData.AddCategory(context, "Electric");
        var water = SeedData.AddCategory(context, "Water");
        SeedData.AddPokemon(context, "Pikachu", category: electric);
        SeedData.AddPokemon(context, "Raichu", category: electric);
        SeedData.AddPokemon(context, "Squirtle", category: water);
        var repository = new CategoryRepository(context);

        var pokemons = repository.GetPokemonByCategory(electric.Id);

        Assert.Equal(2, pokemons.Count);
        Assert.Equal(new[] { "Pikachu", "Raichu" }, pokemons.Select(p => p.Name).OrderBy(n => n));
    }

    [Fact]
    public void GetCategory_WhenUnknown_ReturnsNull()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var repository = new CategoryRepository(context);

        Assert.Null(repository.GetCategory(404));
    }

    [Fact]
    public void CategoryExist_ReflectsDatabaseState()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var category = SeedData.AddCategory(context);
        var repository = new CategoryRepository(context);

        Assert.True(repository.CategoryExist(category.Id));
        Assert.False(repository.CategoryExist(category.Id + 100));
    }

    [Fact]
    public void UpdateCategory_PersistsChanges()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var category = SeedData.AddCategory(context, "Old");
        var repository = new CategoryRepository(context);

        category.Name = "New";
        var saved = repository.UpdateCategory(category);

        Assert.True(saved);
        context.ChangeTracker.Clear();
        Assert.Equal("New", context.Categories.Single().Name);
    }

    [Fact]
    public void DeleteCategory_RemovesRow()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var category = SeedData.AddCategory(context);
        var repository = new CategoryRepository(context);

        var deleted = repository.DeleteCategory(category);

        Assert.True(deleted);
        context.ChangeTracker.Clear();
        Assert.Empty(context.Categories.ToList());
    }
}
