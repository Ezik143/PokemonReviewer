using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using PokemonReviewAPI.Data;
using PokemonReviewAPI.IntegrationTests.Fixtures;
using PokemonReviewAPI.IntegrationTests.TestData;
using PokemonReviewAPI.Models.Dto;

namespace PokemonReviewAPI.IntegrationTests.Api;

[Collection(IntegrationCollection.Name)]
public class CountryEndpointsTests : IntegrationTestBase
{
    public CountryEndpointsTests(PostgresFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public async Task Country_FullCrudRoundTrip()
    {
        using var client = Fixture.Factory.CreateClient();

        var create = await client.PostAsJsonAsync("/api/Country", new CountryCreateDto { Name = "Japan" });
        Assert.Equal(HttpStatusCode.OK, create.StatusCode);
        var createMessage = await create.Content.ReadAsStringAsync();
        Assert.Equal("Successfully created", createMessage);

        var list = await client.GetFromJsonAsync<List<CountryDto>>("/api/Country");
        var created = Assert.Single(list!);
        Assert.Equal("Japan", created.Name);

        var fetched = await client.GetFromJsonAsync<CountryDto>($"/api/Country/{created.Id}");
        Assert.Equal("Japan", fetched!.Name);

        var update = await client.PutAsJsonAsync(
            $"/api/Country/{created.Id}",
            new CountryCreateDto { Name = "Nippon" });
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var updateMessage = await update.Content.ReadAsStringAsync();
        Assert.Equal("Successfully updated", updateMessage);

        var afterUpdate = await client.GetFromJsonAsync<CountryDto>($"/api/Country/{created.Id}");
        Assert.Equal("Nippon", afterUpdate!.Name);

        var delete = await client.DeleteAsync($"/api/Country/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        var deleteMessage = await delete.Content.ReadAsStringAsync();
        Assert.Equal("Successfully deleted", deleteMessage);

        var afterDelete = await client.GetAsync($"/api/Country/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
        var notFoundMessage = await afterDelete.Content.ReadAsStringAsync();
        Assert.Equal("Country not found", notFoundMessage);
    }

    [Fact]
    public async Task PostCountry_WhenNameDuplicatesIgnoringCase_Returns400()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        SeedData.AddCountry(context, "Japan");
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/Country", new CountryCreateDto { Name = " jApan " });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("country already exist", message); // pinned: lowercase message used by the API today
    }

    [Fact]
    public async Task GetCountry_WhenUnknown_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Country/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Country not found", message);
    }

    [Fact]
    public async Task GetCountryByOwner_WhenOwnerExists_ReturnsCountry()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context, "Kanto");
        var owner = SeedData.AddOwner(context, country, "Ash");
        using var client = Fixture.Factory.CreateClient();

        var fetched = await client.GetFromJsonAsync<CountryDto>(
            $"/api/Country/{owner.Id}/GetCountryByOwner");

        Assert.Equal(country.Id, fetched!.Id);
        Assert.Equal("Kanto", fetched.Name);
    }

    [Fact]
    public async Task GetCountryByOwner_WhenOwnerUnknown_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Country/9999/GetCountryByOwner");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Country not found", message);
    }

    [Fact]
    public async Task GetOwnersFromCountry_WhenExists_ReturnsOwners()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var country = SeedData.AddCountry(context, "Kanto");
        SeedData.AddOwner(context, country, "Ash");
        SeedData.AddOwner(context, country, "Misty");
        using var client = Fixture.Factory.CreateClient();

        var owners = await client.GetFromJsonAsync<List<OwnerDto>>(
            $"/api/Country/{country.Id}/GetOwnersFromCountry");

        Assert.Equal(2, owners!.Count);
        Assert.Contains(owners, o => o.FirstName == "Ash");
        Assert.Contains(owners, o => o.FirstName == "Misty");
        Assert.All(owners, o => Assert.Equal(country.Id, o.CountryId));
    }

    [Fact]
    public async Task GetOwnersFromCountry_WhenCountryUnknown_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Country/9999/GetOwnersFromCountry");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode); // bare NotFound(), no message body
    }
}
