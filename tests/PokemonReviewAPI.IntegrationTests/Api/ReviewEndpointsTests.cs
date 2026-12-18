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
public class ReviewEndpointsTests : IntegrationTestBase
{
    public ReviewEndpointsTests(PostgresFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public async Task PostReview_WhenRatingAbove10_Returns400FromAutomaticValidation()
    {
        // [ApiController] + [Range(1, 10)] reject the request before the controller runs,
        // so the controller's own "Pokemon rating limit is 10" message is never used over HTTP.
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/Review", new ReviewCreateDto
        {
            Text = "Too high",
            Rating = 11m,
            PokemonId = 1,
            ReviewerId = 1,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.True(problem!.Errors.ContainsKey("Rating"));
    }

    [Fact]
    public async Task PostReview_WhenRatingIsZero_Returns400EvenThoughTheEntityWouldAcceptIt()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/Review", new ReviewCreateDto
        {
            Text = "Zero",
            Rating = 0m,
            PokemonId = 1,
            ReviewerId = 1,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.True(problem!.Errors.ContainsKey("Rating"));
    }

    [Fact]
    public async Task PostReview_WhenPokemonMissing_Returns404()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var reviewer = SeedData.AddReviewer(context);
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/Review", new ReviewCreateDto
        {
            Text = "Nice",
            Rating = 5m,
            PokemonId = 9999,
            ReviewerId = reviewer.Id,
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Pokemon not found", message);
    }

    [Fact]
    public async Task PostReview_WhenReviewerMissing_Returns404()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/Review", new ReviewCreateDto
        {
            Text = "Nice",
            Rating = 5m,
            PokemonId = pokemon.Id,
            ReviewerId = 9999,
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Reviewer not found", message);
    }

    [Fact]
    public async Task PostReview_WhenValid_Returns200_AndListPinsDtoQuirks()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        var reviewer = SeedData.AddReviewer(context);
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/Review", new ReviewCreateDto
        {
            Text = "Nice",
            Rating = 7.5m,
            PokemonId = pokemon.Id,
            ReviewerId = reviewer.Id,
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var reviews = await client.GetFromJsonAsync<List<ReviewDto>>("/api/Review");
        var review = Assert.Single(reviews!);
        Assert.Equal(pokemon.Id, review.PokemonId);
        Assert.Equal(reviewer.Id, review.ReviewerId);
        Assert.Equal(7, review.Rating);      // decimal 7.5 truncated to int
        Assert.Equal("Nice", review.Text);
    }

    [Fact]
    public async Task GetReview_WhenUnknown_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Review/9999/GetReview");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetReviewsByPokemon_WhenPokemonMissing_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/Review/9999/GetReviewsByPokemon");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetReviewsByPokemon_WhenExists_ReturnsOnlyThatPokemonsReviews()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pikachu = SeedData.AddPokemon(context, "Pikachu");
        var eevee = SeedData.AddPokemon(context, "Eevee");
        var reviewer = SeedData.AddReviewer(context);
        SeedData.AddReview(context, pikachu, reviewer);
        SeedData.AddReview(context, pikachu, reviewer);
        SeedData.AddReview(context, eevee, reviewer);
        using var client = Fixture.Factory.CreateClient();

        var reviews = await client.GetFromJsonAsync<List<ReviewDto>>($"/api/Review/{pikachu.Id}/GetReviewsByPokemon");

        Assert.Equal(2, reviews!.Count);
        Assert.All(reviews, r => Assert.Equal(pikachu.Id, r.PokemonId));
    }

    [Fact]
    public async Task PutReview_WhenValid_UpdatesTextAndRating()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        var reviewer = SeedData.AddReviewer(context);
        var review = SeedData.AddReview(context, pokemon, reviewer, rating: 8m, text: "Solid");
        using var client = Fixture.Factory.CreateClient();

        var update = await client.PutAsJsonAsync(
            $"/api/Review/{review.Id}",
            new ReviewCreateDto
            {
                Text = "Updated body",
                Rating = 6.5m,
                PokemonId = pokemon.Id,
                ReviewerId = reviewer.Id,
            });

        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var message = await update.Content.ReadAsStringAsync();
        Assert.Equal("Successfully updated", message);

        var fetched = await client.GetFromJsonAsync<ReviewDto>($"/api/Review/{review.Id}/GetReview");
        Assert.Equal("Updated body", fetched!.Text);
        Assert.Equal(6, fetched.Rating); // decimal 6.5 truncated to int
    }

    [Fact]
    public async Task PutReview_WhenUnknownId_Returns404()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        var reviewer = SeedData.AddReviewer(context);
        using var client = Fixture.Factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            "/api/Review/9999",
            new ReviewCreateDto
            {
                Text = "Ghost",
                Rating = 5m,
                PokemonId = pokemon.Id,
                ReviewerId = reviewer.Id,
            });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Review not found", message);
    }

    [Fact]
    public async Task DeleteReview_WhenExists_Returns200_AndThen404()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pokemon = SeedData.AddPokemon(context);
        var reviewer = SeedData.AddReviewer(context);
        var review = SeedData.AddReview(context, pokemon, reviewer);
        using var client = Fixture.Factory.CreateClient();

        var delete = await client.DeleteAsync($"/api/Review/{review.Id}");
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        var message = await delete.Content.ReadAsStringAsync();
        Assert.Equal("Successfully deleted", message);

        var afterDelete = await client.GetAsync($"/api/Review/{review.Id}/GetReview");
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
        var notFoundMessage = await afterDelete.Content.ReadAsStringAsync();
        Assert.Equal("Review not found", notFoundMessage);
    }

    [Fact]
    public async Task DeleteReview_WhenUnknownId_Returns404()
    {
        using var client = Fixture.Factory.CreateClient();

        var response = await client.DeleteAsync("/api/Review/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var message = await response.Content.ReadAsStringAsync();
        Assert.Equal("Review not found", message);
    }
}
