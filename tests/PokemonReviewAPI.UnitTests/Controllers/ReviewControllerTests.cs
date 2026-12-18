using Microsoft.AspNetCore.Mvc;
using Moq;
using PokemonReviewAPI.Controllers;
using PokemonReviewAPI.interfaces;
using PokemonReviewAPI.Mappers;
using PokemonReviewAPI.Models.Dto;
using PokemonReviewAPI.Models.Entities;
using PokemonReviewAPI.UnitTests.Builders;

namespace PokemonReviewAPI.UnitTests.Controllers;

public class ReviewControllerTests
{
    private readonly Mock<IReviewRepository> _reviewRepository = new();
    private readonly Mock<IPokemonRepository> _pokemonRepository = new();
    private readonly Mock<IReviewerRepository> _reviewerRepository = new();
    private readonly ReviewMapper _mapper = new();

    private ReviewController CreateController() => new(
        _reviewRepository.Object,
        _mapper,
        _pokemonRepository.Object,
        _reviewerRepository.Object);

    [Fact]
    public void GetReviews_ReturnsMappedList()
    {
        _reviewRepository.Setup(r => r.GetReviews()).Returns(new List<Review>
        {
            EntityBuilders.Review(1, rating: 8m),
            EntityBuilders.Review(2, rating: 9m),
        });

        var result = CreateController().GetReviews();

        var ok = Assert.IsType<OkObjectResult>(result);
        var dtos = Assert.IsType<List<ReviewDto>>(ok.Value);
        Assert.Equal(2, dtos.Count);
        Assert.Equal(new[] { 8, 9 }, dtos.Select(d => d.Rating));
    }

    [Fact]
    public void GetReview_WhenMissing_ReturnsNotFound()
    {
        _reviewRepository.Setup(r => r.ReviewExist(5)).Returns(false);

        var result = CreateController().GetReview(5);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Review not found", notFound.Value);
    }

    [Fact]
    public void GetReview_WhenExists_ReturnsMappedDto()
    {
        _reviewRepository.Setup(r => r.ReviewExist(5)).Returns(true);
        _reviewRepository.Setup(r => r.GetReview(5)).Returns(EntityBuilders.Review(5, title: "Great"));

        var result = CreateController().GetReview(5);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<ReviewDto>(ok.Value);
        Assert.Equal(5, dto.Id);
        Assert.Equal("Great", dto.Title);
    }

    [Fact]
    public void GetReviewsByPokemon_WhenPokemonMissing_ReturnsNotFound()
    {
        _pokemonRepository.Setup(r => r.PokemonExist(3)).Returns(false);

        var result = CreateController().GetReviewsByPokemon(3);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Pokemon not found", notFound.Value);
    }

    [Fact]
    public void GetReviewsByPokemon_WhenExists_ReturnsMappedList()
    {
        _pokemonRepository.Setup(r => r.PokemonExist(3)).Returns(true);
        _reviewRepository.Setup(r => r.GetReviewOfPokemon(3)).Returns(new List<Review> { EntityBuilders.Review(1), EntityBuilders.Review(2) });

        var result = CreateController().GetReviewsByPokemon(3);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dtos = Assert.IsType<List<ReviewDto>>(ok.Value);
        Assert.Equal(2, dtos.Count);
    }

    [Fact]
    public void CreateReview_WhenPokemonMissing_ReturnsNotFound()
    {
        _pokemonRepository.Setup(r => r.PokemonExist(1)).Returns(false);

        var result = CreateController().createReview(new ReviewCreateDto { Rating = 5m, PokemonId = 1, ReviewerId = 2 });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Pokemon not found", notFound.Value);
        _reviewRepository.Verify(r => r.CreateReviews(It.IsAny<Review>()), Times.Never);
    }

    [Fact]
    public void CreateReview_WhenReviewerMissing_ReturnsNotFound()
    {
        _pokemonRepository.Setup(r => r.PokemonExist(1)).Returns(true);
        _reviewerRepository.Setup(r => r.ReviewerExist(2)).Returns(false);

        var result = CreateController().createReview(new ReviewCreateDto { Rating = 5m, PokemonId = 1, ReviewerId = 2 });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Reviewer not found", notFound.Value);
    }

    [Fact]
    public void CreateReview_WhenRatingAboveTen_ReturnsBadRequestWithLimitMessage()
    {
        _pokemonRepository.Setup(r => r.PokemonExist(1)).Returns(true);
        _reviewerRepository.Setup(r => r.ReviewerExist(2)).Returns(true);

        var result = CreateController().createReview(new ReviewCreateDto { Rating = 10.5m, PokemonId = 1, ReviewerId = 2 });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Pokemon rating limit is 10", badRequest.Value);
        _reviewRepository.Verify(r => r.CreateReviews(It.IsAny<Review>()), Times.Never);
    }

    [Fact]
    public void CreateReview_WhenValid_SetsForeignKeysAndReturnsOk()
    {
        Review? created = null;
        _pokemonRepository.Setup(r => r.PokemonExist(1)).Returns(true);
        _reviewerRepository.Setup(r => r.ReviewerExist(2)).Returns(true);
        _reviewRepository
            .Setup(r => r.CreateReviews(It.IsAny<Review>()))
            .Callback<Review>(review => created = review)
            .Returns(true);

        var result = CreateController().createReview(new ReviewCreateDto
        {
            Text = "Nice",
            Rating = 7.5m,
            PokemonId = 1,
            ReviewerId = 2,
        });

        Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(created);
        Assert.Equal(1, created!.PokemonId);
        Assert.Equal(2, created.ReviewerId);
        Assert.Equal(7.5m, created.Rating);
    }

    [Fact]
    public void CreateReview_WhenSaveFails_ReturnsBadRequestWithModelStateError()
    {
        var controller = CreateController();
        _pokemonRepository.Setup(r => r.PokemonExist(1)).Returns(true);
        _reviewerRepository.Setup(r => r.ReviewerExist(2)).Returns(true);
        _reviewRepository.Setup(r => r.CreateReviews(It.IsAny<Review>())).Returns(false);

        var result = controller.createReview(new ReviewCreateDto { Rating = 5m, PokemonId = 1, ReviewerId = 2 });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            e => e.ErrorMessage == "Something went wrong while saving");
    }

    [Fact]
    public void UpdateReview_WhenReviewMissing_ReturnsNotFound()
    {
        _reviewRepository.Setup(r => r.ReviewExist(1)).Returns(false);

        var result = CreateController().UpdateReview(1, new ReviewCreateDto { Rating = 5m, PokemonId = 1, ReviewerId = 2 });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Review not found", notFound.Value);
    }

    [Fact]
    public void UpdateReview_WhenPokemonMissing_ReturnsNotFound()
    {
        _reviewRepository.Setup(r => r.ReviewExist(1)).Returns(true);
        _pokemonRepository.Setup(r => r.PokemonExist(1)).Returns(false);

        var result = CreateController().UpdateReview(1, new ReviewCreateDto { Rating = 5m, PokemonId = 1, ReviewerId = 2 });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Pokemon not found", notFound.Value);
    }

    [Fact]
    public void UpdateReview_WhenReviewerMissing_ReturnsNotFound()
    {
        _reviewRepository.Setup(r => r.ReviewExist(1)).Returns(true);
        _pokemonRepository.Setup(r => r.PokemonExist(1)).Returns(true);
        _reviewerRepository.Setup(r => r.ReviewerExist(2)).Returns(false);

        var result = CreateController().UpdateReview(1, new ReviewCreateDto { Rating = 5m, PokemonId = 1, ReviewerId = 2 });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Reviewer not found", notFound.Value);
    }

    [Fact]
    public void UpdateReview_WhenValid_UpdatesAndReturnsOk()
    {
        var review = EntityBuilders.Review(1);
        _reviewRepository.Setup(r => r.ReviewExist(1)).Returns(true);
        _pokemonRepository.Setup(r => r.PokemonExist(3)).Returns(true);
        _reviewerRepository.Setup(r => r.ReviewerExist(4)).Returns(true);
        _reviewRepository.Setup(r => r.GetReview(1)).Returns(review);
        _reviewRepository.Setup(r => r.UpdateReview(review)).Returns(true);

        var result = CreateController().UpdateReview(1, new ReviewCreateDto
        {
            Text = "Updated",
            Rating = 6m,
            PokemonId = 3,
            ReviewerId = 4,
        });

        Assert.IsType<OkObjectResult>(result);
        Assert.Equal(6m, review.Rating);
        Assert.Equal(3, review.PokemonId);
        Assert.Equal(4, review.ReviewerId);
    }

    [Fact]
    public void DeleteReview_WhenMissing_ReturnsNotFound()
    {
        _reviewRepository.Setup(r => r.ReviewExist(9)).Returns(false);

        var result = CreateController().DeleteReview(9);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Review not found", notFound.Value);
    }

    [Fact]
    public void DeleteReview_WhenValid_DeletesAndReturnsOk()
    {
        var review = EntityBuilders.Review(9);
        _reviewRepository.Setup(r => r.ReviewExist(9)).Returns(true);
        _reviewRepository.Setup(r => r.GetReview(9)).Returns(review);
        _reviewRepository.Setup(r => r.DeleteReview(review)).Returns(true);

        var result = CreateController().DeleteReview(9);

        Assert.IsType<OkObjectResult>(result);
        _reviewRepository.Verify(r => r.DeleteReview(review), Times.Once);
    }
}
