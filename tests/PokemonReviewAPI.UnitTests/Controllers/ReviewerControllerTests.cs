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
    public async Task GetReviewer_WhenMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.ReviewerExist(7)).Returns(false);

        var result = await CreateController().GetReviewer(7);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Reviewer not found", notFound.Value);
    }

    [Fact]
    public async Task GetReviewer_WhenExists_ReturnsMappedDto()
    {
        _repository.Setup(r => r.ReviewerExist(7)).Returns(true);
        _repository.Setup(r => r.GetReviewById(7)).ReturnsAsync(EntityBuilders.Reviewer(7, "Brock"));

        var result = await CreateController().GetReviewer(7);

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
    public void CreateReview_WhenDtoIsNull_ReturnsBadRequest()
    {
        var result = CreateController().CreateReview(null!);

        Assert.IsType<BadRequestObjectResult>(result);
        _repository.Verify(r => r.CreateReviewer(It.IsAny<Reviewer>()), Times.Never);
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

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Successfully created", ok.Value);
        _repository.Verify(
            r => r.CreateReviewer(It.Is<Reviewer>(v => v.FirstName == "Tracey" && v.LastName == "Sketchit")),
            Times.Once);
    }

    [Fact]
    public async Task UpdateReviewer_WhenMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.ReviewerExist(3)).Returns(false);

        var result = await CreateController().UpdateReviewer(3, new ReviewerCreateDto { FirstName = "A", LastName = "B" });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Reviewer not found", notFound.Value);
    }

    [Fact]
    public async Task UpdateReviewer_WhenDtoIsNull_ReturnsBadRequest()
    {
        var result = await CreateController().UpdateReviewer(3, null!);

        Assert.IsType<BadRequestObjectResult>(result);
        _repository.Verify(r => r.ReviewerExist(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task UpdateReviewer_WhenValid_UpdatesAndReturnsOk()
    {
        var reviewer = EntityBuilders.Reviewer(3, "Old", "Name");
        _repository.Setup(r => r.ReviewerExist(3)).Returns(true);
        _repository.Setup(r => r.GetReviewById(3)).ReturnsAsync(reviewer);
        _repository.Setup(r => r.UpdateReviewer(reviewer)).Returns(true);

        var result = await CreateController().UpdateReviewer(3, new ReviewerCreateDto { FirstName = "New", LastName = "Name" });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Successfully updated", ok.Value);
        Assert.Equal("New", reviewer.FirstName);
        _repository.Verify(r => r.UpdateReviewer(reviewer), Times.Once);
    }

    [Fact]
    public async Task UpdateReviewer_WhenSaveFails_ReturnsBadRequestWithModelStateError()
    {
        var controller = CreateController();
        var reviewer = EntityBuilders.Reviewer(3, "Old", "Name");
        _repository.Setup(r => r.ReviewerExist(3)).Returns(true);
        _repository.Setup(r => r.GetReviewById(3)).ReturnsAsync(reviewer);
        _repository.Setup(r => r.UpdateReviewer(reviewer)).Returns(false);

        var result = await controller.UpdateReviewer(3, new ReviewerCreateDto { FirstName = "New", LastName = "Name" });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            e => e.ErrorMessage == "Something went wrong while saving");
    }

    [Fact]
    public async Task DeleteReviewer_WhenMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.ReviewerExist(3)).Returns(false);

        var result = await CreateController().DeleteReviewer(3);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Reviewer not found", notFound.Value);
    }

    [Fact]
    public async Task DeleteReviewer_WhenValid_DeletesAndReturnsOk()
    {
        var reviewer = EntityBuilders.Reviewer(3);
        _repository.Setup(r => r.ReviewerExist(3)).Returns(true);
        _repository.Setup(r => r.GetReviewById(3)).ReturnsAsync(reviewer);
        _repository.Setup(r => r.DeleteReviewer(reviewer)).Returns(true);

        var result = await CreateController().DeleteReviewer(3);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Successfully deleted", ok.Value);
        _repository.Verify(r => r.DeleteReviewer(reviewer), Times.Once);
    }

    [Fact]
    public async Task DeleteReviewer_WhenSaveFails_ReturnsBadRequestWithModelStateError()
    {
        var controller = CreateController();
        var reviewer = EntityBuilders.Reviewer(3);
        _repository.Setup(r => r.ReviewerExist(3)).Returns(true);
        _repository.Setup(r => r.GetReviewById(3)).ReturnsAsync(reviewer);
        _repository.Setup(r => r.DeleteReviewer(reviewer)).Returns(false);

        var result = await controller.DeleteReviewer(3);

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            e => e.ErrorMessage == "Something went wrong while saving");
    }
}
