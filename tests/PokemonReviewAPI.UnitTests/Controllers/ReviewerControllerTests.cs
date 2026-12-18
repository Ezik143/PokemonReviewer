using Microsoft.AspNetCore.Mvc;
using Moq;
using PokemonReviewAPI.Controllers;
using PokemonReviewAPI.interfaces;
using PokemonReviewAPI.Mappers;
using PokemonReviewAPI.Models.Dto;
using PokemonReviewAPI.Models.Entities;
using PokemonReviewAPI.UnitTests.Builders;

namespace PokemonReviewAPI.UnitTests.Controllers;

public class ReviewerControllerTests
{
    private readonly Mock<IReviewerRepository> _repository = new();
    private readonly ReviewerMapper _reviewerMapper = new();
    private readonly ReviewMapper _reviewMapper = new();

    private ReviewerController CreateController() =>
        new(_repository.Object, _reviewerMapper, _reviewMapper);

    [Fact]
    public void GetReviewer_WhenMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.ReviewerExist(7)).Returns(false);

        var result = CreateController().GetReviewer(7);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Reviewer not found", notFound.Value);
    }

    [Fact]
    public void GetReviewer_WhenExists_ReturnsMappedDto()
    {
        _repository.Setup(r => r.ReviewerExist(7)).Returns(true);
        _repository.Setup(r => r.GetReviewer(7)).Returns(EntityBuilders.Reviewer(7, "Brock"));

        var result = CreateController().GetReviewer(7);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<ReviewerDto>(ok.Value);
        Assert.Equal("Brock", dto.FirstName);
    }

    [Fact]
    public void GetReviewsByReviewer_WhenReviewerMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.ReviewerExist(7)).Returns(false);

        var result = CreateController().GetReviewsByReviewer(7);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Reviewer not found", notFound.Value);
    }

    [Fact]
    public void GetReviewsByReviewer_WhenExists_ReturnsMappedReviews()
    {
        _repository.Setup(r => r.ReviewerExist(7)).Returns(true);
        _repository.Setup(r => r.GetReviewsByReviewer(7)).Returns(new List<Review> { EntityBuilders.Review(1), EntityBuilders.Review(2) });

        var result = CreateController().GetReviewsByReviewer(7);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dtos = Assert.IsType<List<ReviewDto>>(ok.Value);
        Assert.Equal(2, dtos.Count);
    }

    [Fact]
    public void CreateReviewer_WhenSaveFails_ReturnsBadRequestWithModelStateError()
    {
        var controller = CreateController();
        _repository.Setup(r => r.CreateReviewer(It.IsAny<Reviewer>())).Returns(false);

        var result = controller.CreateReview(new ReviewerCreateDto { FirstName = "Tracey", LastName = "Sketchit" });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            e => e.ErrorMessage == "something wrong while saving");
    }

    [Fact]
    public void CreateReviewer_WhenValid_CreatesAndReturnsOk()
    {
        _repository.Setup(r => r.CreateReviewer(It.IsAny<Reviewer>())).Returns(true);

        var result = CreateController().CreateReview(new ReviewerCreateDto { FirstName = "Tracey", LastName = "Sketchit" });

        Assert.IsType<OkObjectResult>(result);
        _repository.Verify(
            r => r.CreateReviewer(It.Is<Reviewer>(v => v.FirstName == "Tracey" && v.LastName == "Sketchit")),
            Times.Once);
    }

    [Fact]
    public void UpdateReviewer_WhenMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.ReviewerExist(3)).Returns(false);

        var result = CreateController().UpdateReviewer(3, new ReviewerCreateDto { FirstName = "A", LastName = "B" });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Reviewer not found", notFound.Value);
    }

    [Fact]
    public void UpdateReviewer_WhenValid_UpdatesAndReturnsOk()
    {
        var reviewer = EntityBuilders.Reviewer(3, "Old", "Name");
        _repository.Setup(r => r.ReviewerExist(3)).Returns(true);
        _repository.Setup(r => r.GetReviewer(3)).Returns(reviewer);
        _repository.Setup(r => r.UpdateReviewer(reviewer)).Returns(true);

        var result = CreateController().UpdateReviewer(3, new ReviewerCreateDto { FirstName = "New", LastName = "Name" });

        Assert.IsType<OkObjectResult>(result);
        Assert.Equal("New", reviewer.FirstName);
    }

    [Fact]
    public void DeleteReviewer_WhenMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.ReviewerExist(3)).Returns(false);

        var result = CreateController().DeleteReviewer(3);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Reviewer not found", notFound.Value);
    }

    [Fact]
    public void DeleteReviewer_WhenValid_DeletesAndReturnsOk()
    {
        var reviewer = EntityBuilders.Reviewer(3);
        _repository.Setup(r => r.ReviewerExist(3)).Returns(true);
        _repository.Setup(r => r.GetReviewer(3)).Returns(reviewer);
        _repository.Setup(r => r.DeleteReviewer(reviewer)).Returns(true);

        var result = CreateController().DeleteReviewer(3);

        Assert.IsType<OkObjectResult>(result);
        _repository.Verify(r => r.DeleteReviewer(reviewer), Times.Once);
    }
}
