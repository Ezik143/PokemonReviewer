using System.Net;
using System.Net.Http.Json;
using PokemonReviewAPI.IntegrationTests.Fixtures;
using PokemonReviewAPI.Models.Dto;

namespace PokemonReviewAPI.IntegrationTests.Api;

[Collection(IntegrationCollection.Name)]
public class SmokeTests : IntegrationTestBase
{
    public SmokeTests(PostgresFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public async Task GetPokemons_OnEmptyDatabase_ReturnsEmptyPage()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Pokemon/pokemons");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<PagedResultDto<PokemonDto>>();
        Assert.NotNull(payload);
        Assert.Empty(payload!.Items);
        Assert.Equal(0, payload.TotalCount);
    }
}
