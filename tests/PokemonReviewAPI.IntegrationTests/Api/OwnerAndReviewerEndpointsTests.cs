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
public class OwnerAndReviewerEndpointsTests : IntegrationTestBase
{
    public OwnerAndReviewerEndpointsTests(PostgresFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public async Task GetOwners_ReturnsPagedJsonShape()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        SeedData.AddOwner(context, country, "Ash");
        SeedData.AddOwner(context, country, "Misty");
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Owner?pageNumber=1&pageSize=10");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<PagedResultDto<OwnerDto>>();
        Assert.Equal(2, payload!.TotalCount);
        Assert.Equal(2, payload.Items.Count);
    }

    [Fact]
    public async Task GetOwners_WhenPageSizeAbove50_Returns400()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Owner?pageSize=51");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("pageNumber must be >= 1 and pageSize must be between 1 and 50.", message);
    }

    [Fact]
    public async Task PostOwner_WhenCountryMissing_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/Owner", new OwnerCreateDto
        {
            FirstName = "Ash",
            LastName = "Ketchum",
            Gym = "Pallet",
            CountryId = 9999,
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Country not found", message);
    }

    [Fact]
    public async Task PostOwner_WhenValid_Returns200_AndCanBeReadBack()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        using var client = Fixture.Factory.CreateClient();

        var create = await client.PostAsJsonAsync("/api/Owner", new OwnerCreateDto
        {
            FirstName = "Ash",
            LastName = "Ketchum",
            Gym = "Pallet",
            CountryId = country.Id,
        });

        Assert.Equal(HttpStatusCode.OK, create.StatusCode);

        var payload = await client.GetFromJsonAsync<PagedResultDto<OwnerDto>>("/api/Owner");
        var owner = Assert.Single(payload!.Items);
        Assert.Equal("Ash", owner.FirstName);
        Assert.Equal(country.Id, owner.CountryId);
    }

    [Fact]
    public async Task GetOwnersofPokemon_UsesJoinTableThroughHttp()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        var ash = SeedData.AddOwner(context, country, "Ash");
        SeedData.AddOwner(context, country, "Misty");
        var pikachu = SeedData.AddPokemon(context, "Pikachu", owner: ash);
        using var client = Fixture.Factory.CreateClient();

        var owners = await client.GetFromJsonAsync<List<OwnerDto>>($"/api/Owner/{pikachu.Id}/GetOwnersofPokemon");

        var owner = Assert.Single(owners!);
        Assert.Equal("Ash", owner.FirstName);
    }

    [Fact]
    public async Task Reviewer_CreateThenRead_WorksThroughHttp()
    {
        using var client = Fixture.Factory.CreateClient();

        var create = await client.PostAsJsonAsync("/api/Reviewer", new ReviewerCreateDto
        {
            FirstName = "Tracey",
            LastName = "Sketchit",
        });
        Assert.Equal(HttpStatusCode.OK, create.StatusCode);

        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var reviewerId = context.Reviewers.Single().Id;

        var reviewer = await client.GetFromJsonAsync<ReviewerDto>($"/api/Reviewer/{reviewerId}/GetReviewer");
        Assert.Equal("Tracey", reviewer!.FirstName);
    }

    [Fact]
    public async Task GetReviewer_WhenUnknown_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Reviewer/9999/GetReviewer");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostReviewer_WhenFirstNameIsEmpty_Returns400ValidationProblem()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/Reviewer", new ReviewerCreateDto
        {
            FirstName = "",
            LastName = "Sketchit",
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.True(problem!.Errors.ContainsKey("FirstName"));
    }

    [Fact]
    public async Task GetOwnerById_WhenExists_ReturnsOwner()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        var owner = SeedData.AddOwner(context, country, "Ash", "Ketchum", "Pallet Town");
        using var client = Fixture.Factory.CreateClient();

        var fetched = await client.GetFromJsonAsync<OwnerDto>($"/api/Owner/{owner.Id}/GetOwnerById");

        Assert.Equal(owner.Id, fetched!.Id);
        Assert.Equal("Ash", fetched.FirstName);
        Assert.Equal("Ketchum", fetched.LastName);
        Assert.Equal(country.Id, fetched.CountryId);
    }

    [Fact]
    public async Task GetOwnerById_WhenUnknown_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Owner/9999/GetOwnerById");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Owner not found", message);
    }

    [Fact]
    public async Task GetPokemonByOwner_WhenExists_ReturnsPokemons()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        var owner = SeedData.AddOwner(context, country);
        SeedData.AddPokemon(context, "Pikachu", owner: owner);
        SeedData.AddPokemon(context, "Eevee", owner: owner);
        using var client = Fixture.Factory.CreateClient();

        var pokemons = await client.GetFromJsonAsync<List<PokemonDto>>(
            $"/api/Owner/{owner.Id}/GetPokemonByOwner");

        Assert.Equal(2, pokemons!.Count);
        Assert.Contains(pokemons, p => p.Name == "Pikachu");
        Assert.Contains(pokemons, p => p.Name == "Eevee");
    }

    [Fact]
    public async Task GetPokemonByOwner_WhenOwnerUnknown_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Owner/9999/GetPokemonByOwner");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Owner not found", message);
    }

    [Fact]
    public async Task PutOwner_WhenValid_UpdatesFirstName()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        var owner = SeedData.AddOwner(context, country, "Ash");
        using var client = Fixture.Factory.CreateClient();

        var update = await client.PutAsJsonAsync(
            $"/api/Owner/{owner.Id}",
            new OwnerCreateDto
            {
                FirstName = "Brock",
                LastName = "Rockefeller",
                Gym = "Pewter",
                CountryId = country.Id,
            });

        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var message = await update.Content.ReadAsStringAsync();
        Assert.Equal("Successfully updated", message);

        var fetched = await client.GetFromJsonAsync<OwnerDto>($"/api/Owner/{owner.Id}/GetOwnerById");
        Assert.Equal("Brock", fetched!.FirstName);
        Assert.Equal("Pewter", fetched.Gym);
    }

    [Fact]
    public async Task PutOwner_WhenUnknownId_Returns404()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            "/api/Owner/9999",
            new OwnerCreateDto
            {
                FirstName = "Brock",
                LastName = "Rockefeller",
                Gym = "Pewter",
                CountryId = country.Id,
            });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Owner not found", message);
    }

    [Fact]
    public async Task PutOwner_WhenCountryDoesNotExist_Returns404CountryNotFound()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        var owner = SeedData.AddOwner(context, country);
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            $"/api/Owner/{owner.Id}",
            new OwnerCreateDto
            {
                FirstName = "Ash",
                LastName = "Ketchum",
                Gym = "Pallet",
                CountryId = 9999,
            });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Country not found", message);
    }

    [Fact]
    public async Task DeleteOwner_WhenExists_Returns200_AndThen404()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context);
        var owner = SeedData.AddOwner(context, country);
        using var client = Fixture.Factory.CreateClient();

        var delete = await client.DeleteAsync($"/api/Owner/{owner.Id}");
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        var message = await delete.Content.ReadAsStringAsync();
        Assert.Equal("Successfully deleted", message);

        var afterDelete = await client.GetAsync($"/api/Owner/{owner.Id}/GetOwnerById");
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }

    [Fact]
    public async Task DeleteOwner_WhenUnknownId_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.DeleteAsync("/api/Owner/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Owner not found", message);
    }

    [Fact]
    public async Task GetReviewsByReviewer_WhenExists_ReturnsOnlyThatReviewersReviews()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        var reviewer = SeedData.AddReviewer(context, "Misty");
        var other = SeedData.AddReviewer(context, "Tracey");
        SeedData.AddReview(context, pokemon, reviewer, text: "First");
        SeedData.AddReview(context, pokemon, reviewer, text: "Second");
        SeedData.AddReview(context, pokemon, other, text: "Not mine");
        using var client = Fixture.Factory.CreateClient();

        var reviews = await client.GetFromJsonAsync<List<ReviewDto>>(
            $"/api/Reviewer/{reviewer.Id}/GetReviewsByReviewer");

        Assert.Equal(2, reviews!.Count);
        Assert.All(reviews, r => Assert.Equal(reviewer.Id, r.ReviewerId));
    }

    [Fact]
    public async Task GetReviewsByReviewer_WhenUnknown_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Reviewer/9999/GetReviewsByReviewer");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Reviewer not found", message);
    }

    [Fact]
    public async Task PutReviewer_WhenValid_UpdatesFirstName()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var reviewer = SeedData.AddReviewer(context, "Tracey");
        using var client = Fixture.Factory.CreateClient();

        var update = await client.PutAsJsonAsync(
            $"/api/Reviewer/{reviewer.Id}",
            new ReviewerCreateDto { FirstName = "Gary", LastName = "Oak" });

        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var message = await update.Content.ReadAsStringAsync();
        Assert.Equal("Successfully updated", message);

        var fetched = await client.GetFromJsonAsync<ReviewerDto>($"/api/Reviewer/{reviewer.Id}/GetReviewer");
        Assert.Equal("Gary", fetched!.FirstName);
        Assert.Equal("Oak", fetched.LastName);
    }

    [Fact]
    public async Task PutReviewer_WhenUnknownId_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            "/api/Reviewer/9999",
            new ReviewerCreateDto { FirstName = "Gary", LastName = "Oak" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Reviewer not found", message);
    }

    [Fact]
    public async Task DeleteReviewer_WhenExists_Returns200_AndThen404()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var reviewer = SeedData.AddReviewer(context);
        using var client = Fixture.Factory.CreateClient();

        var delete = await client.DeleteAsync($"/api/Reviewer/{reviewer.Id}");
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        var message = await delete.Content.ReadAsStringAsync();
        Assert.Equal("Successfully deleted", message);

        var afterDelete = await client.GetAsync($"/api/Reviewer/{reviewer.Id}/GetReviewer");
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }

    [Fact]
    public async Task DeleteReviewer_WhenUnknownId_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.DeleteAsync("/api/Reviewer/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Reviewer not found", message);
    }
}
