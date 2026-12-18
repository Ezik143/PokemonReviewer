using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using PokemonReviewAPI.Data;
using PokemonReviewAPI.IntegrationTests.Fixtures;
using PokemonReviewAPI.IntegrationTests.TestData;
using PokemonReviewAPI.Models.Dto;

namespace PokemonReviewAPI.IntegrationTests.Api;

[Collection(IntegrationCollection.Name)]
public class CategoryEndpointsTests : IntegrationTestBase
{
    public CategoryEndpointsTests(PostgresFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public async Task Category_FullCrudRoundTrip()
    {
        using var client = Fixture.Factory.CreateClient();

        var create = await client.PostAsJsonAsync("/api/Category", new CategoryCreateDto { Name = "Fire" });
        Assert.Equal(HttpStatusCode.OK, create.StatusCode);

        var list = await client.GetFromJsonAsync<List<CategoryDto>>("/api/Category");
        var created = Assert.Single(list!);
        Assert.Equal("Fire", created.Name);

        var update = await client.PutAsJsonAsync(
            $"/api/Category/{created.Id}",
            new CategoryCreateDto { Name = "Flame" });
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);

        var fetched = await client.GetFromJsonAsync<CategoryDto>($"/api/Category/{created.Id}");
        Assert.Equal("Flame", fetched!.Name);

        var delete = await client.DeleteAsync($"/api/Category/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);

        var afterDelete = await client.GetAsync($"/api/Category/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }

    [Fact]
    public async Task PostCategory_WhenNameDuplicatesIgnoringCase_Returns400()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        SeedData.AddCategory(context, "Fire");
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/Category", new CategoryCreateDto { Name = " fire " });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Category already exist", message); // pinned: message used by the API today
    }

    [Fact]
    public async Task PostCategory_WhenNameIsEmpty_Returns400ValidationProblem()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/Category", new CategoryCreateDto { Name = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.True(problem!.Errors.ContainsKey("Name"));
    }

    [Fact]
    public async Task PostCategory_WhenNameExceeds50Characters_Returns400ValidationProblem()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/Category",
            new CategoryCreateDto { Name = new string('x', 51) });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.True(problem!.Errors.ContainsKey("Name"));
    }

    [Fact]
    public async Task GetCategory_WhenUnknown_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Category/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetPokemonByCategory_WhenExists_ReturnsPokemons()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var category = SeedData.AddCategory(context, "Electric");
        SeedData.AddPokemon(context, "Pikachu", category: category);
        SeedData.AddPokemon(context, "Eevee", category: category);
        using var client = Fixture.Factory.CreateClient();

        var pokemons = await client.GetFromJsonAsync<List<PokemonDto>>(
            $"/api/Category/{category.Id}/PokemonCategory");

        Assert.Equal(2, pokemons!.Count);
        Assert.Contains(pokemons, p => p.Name == "Pikachu");
        Assert.Contains(pokemons, p => p.Name == "Eevee");
    }

    [Fact]
    public async Task GetPokemonByCategory_WhenCategoryUnknown_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Category/9999/PokemonCategory");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Not found", message); // pinned: casing used by the API today
    }
}
