using PokemonReviewAPI.Models.Entities;

namespace PokemonReviewAPI.UnitTests.Models;

public class ReviewEntityTests
{
    [Fact]
    public void Rating_WhenExactlyTen_IsAccepted()
    {
        var review = new Review();

        review.Rating = 10m;

        Assert.Equal(10m, review.Rating);
    }

    [Fact]
    public void Rating_WhenAboveTen_Throws()
    {
        var review = new Review();

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => review.Rating = 10.5m);

        Assert.Contains("limit is 10", exception.Message);
    }

    [Fact]
    public void Rating_WhenZero_IsAccepted()
    {
        // Pinned current behaviour: the setter only guards the upper bound.
        // The HTTP layer additionally rejects 0 via [Range(1, 10)].
        var review = new Review();

        review.Rating = 0m;

        Assert.Equal(0m, review.Rating);
    }

    [Fact]
    public void Rating_WhenNegative_IsAccepted()
    {
        // Pinned current behaviour (candidate bug): only the upper bound is guarded.
        var review = new Review();

        review.Rating = -1m;

        Assert.Equal(-1m, review.Rating);
    }
}
