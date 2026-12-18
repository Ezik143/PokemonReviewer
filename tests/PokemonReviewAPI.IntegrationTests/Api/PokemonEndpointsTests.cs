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
public class PokemonEndpointsTests : IntegrationTestBase
{
    public PokemonEndpointsTests(PostgresFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public async Task GetPokemons_ReturnsPagedJsonShape()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        SeedData.AddPokemon(context, "Pikachu");
        SeedData.AddPokemon(context, "Eevee");
        SeedData.AddPokemon(context, "Charmander");
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Pokemon/pokemons?pageNumber=1&pageSize=2");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<PagedResultDto<PokemonDto>>();
        Assert.NotNull(payload);
        Assert.Equal(1, payload!.PageNumber);
        Assert.Equal(2, payload.PageSize);
        Assert.Equal(3, payload.TotalCount);
        Assert.Equal(2, payload.TotalPages);
        Assert.True(payload.HasNextPage);
        Assert.False(payload.HasPreviousPage);
        Assert.Equal(2, payload.Items.Count);
    }

    [Fact]
    public async Task GetPokemons_WhenPageSizeAbove50_Returns400()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Pokemon/pokemons?pageSize=51");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("pageNumber must be >= 1 and pageSize must be between 1 and 50.", message);
    }

    [Fact]
    public async Task GetPokemon_WhenUnknownId_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Pokemon/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetPokemonByName_IsCaseSensitive()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        SeedData.AddPokemon(context, "Pikachu");
        using var client = Fixture.Factory.CreateClient();

        var exact = await client.GetAsync("/api/Pokemon/Pikachu/name");
        var lowerCase = await client.GetAsync("/api/Pokemon/pikachu/name");

        Assert.Equal(HttpStatusCode.OK, exact.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, lowerCase.StatusCode);
    }

    [Fact]
    public async Task PostPokemon_WhenNameIsEmpty_Returns400ValidationProblem()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/Pokemon?catId=1", new PokemonCreateDto { Name = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.True(problem!.Errors.ContainsKey("Name"));
    }

    [Fact]
    public async Task PostPokemon_WithExistingCategory_Returns200_AndAppearsInList()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var category = SeedData.AddCategory(context);
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            $"/api/Pokemon?catId={category.Id}",
            new PokemonCreateDto { Name = "Eevee", Picture = "eevee.png" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("sucessfully created", message); // pinned: typo in the API's response

        var list = await client.GetFromJsonAsync<PagedResultDto<PokemonDto>>("/api/Pokemon/pokemons");
        Assert.Contains(list!.Items, p => p.Name == "Eevee");
    }

    [Fact]
    public async Task PostPokemon_WithUnknownCategory_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/Pokemon?catId=9999",
            new PokemonCreateDto { Name = "Eevee" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Category not found", message);
    }

    [Fact]
    public async Task GetPokemonRating_WhenPokemonHasNoReviews_ReturnsZero()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync($"/api/Pokemon/{pokemon.Id}/rating");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0m, await response.Content.ReadFromJsonAsync<decimal>());
    }

    [Fact]
    public async Task GetPokemon_WhenExists_ReturnsPokemon()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context, "Eevee", "eevee.png");
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync($"/api/Pokemon/{pokemon.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<PokemonDto>();
        Assert.Equal(pokemon.Id, payload!.Id);
        Assert.Equal("Eevee", payload.Name);
        Assert.Equal("eevee.png", payload.Picture);
    }

    [Fact]
    public async Task PutPokemon_WhenValid_UpdatesNameAndPicture()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context, "Pikachu");
        using var client = Fixture.Factory.CreateClient();

        var update = await client.PutAsJsonAsync(
            $"/api/Pokemon/{pokemon.Id}",
            new PokemonCreateDto { Name = "Raichu", Picture = "raichu.png" });

        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var message = await update.Content.ReadAsStringAsync();
        Assert.Equal("Successfully updated", message);

        var fetched = await client.GetFromJsonAsync<PokemonDto>($"/api/Pokemon/{pokemon.Id}");
        Assert.Equal("Raichu", fetched!.Name);
        Assert.Equal("raichu.png", fetched.Picture);
    }

    [Fact]
    public async Task PutPokemon_WhenUnknownId_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            "/api/Pokemon/9999",
            new PokemonCreateDto { Name = "Raichu", Picture = "raichu.png" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Pokemon not found", message);
    }

    [Fact]
    public async Task PutPokemon_WhenNameDuplicatesAnotherPokemon_Returns400()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        SeedData.AddPokemon(context, "Pikachu");
        var eevee = SeedData.AddPokemon(context, "Eevee");
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            $"/api/Pokemon/{eevee.Id}",
            new PokemonCreateDto { Name = " pikachu " });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Pokemon already exist", message);
    }

    [Fact]
    public async Task DeletePokemon_WhenExists_Returns200_AndThen404()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        using var client = Fixture.Factory.CreateClient();

        var delete = await client.DeleteAsync($"/api/Pokemon/{pokemon.Id}");
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        var message = await delete.Content.ReadAsStringAsync();
        Assert.Equal("Successfully deleted", message);

        var afterDelete = await client.GetAsync($"/api/Pokemon/{pokemon.Id}");
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }

    [Fact]
    public async Task DeletePokemon_WhenUnknownId_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.DeleteAsync("/api/Pokemon/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Pokemon not found", message);
    }
}
