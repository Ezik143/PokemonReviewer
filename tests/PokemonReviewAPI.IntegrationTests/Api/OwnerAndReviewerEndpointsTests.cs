using System.Net;
using System.Net.Http.Json;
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
    }
}
