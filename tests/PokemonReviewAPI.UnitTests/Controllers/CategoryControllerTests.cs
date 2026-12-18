using Microsoft.AspNetCore.Mvc;
using Moq;
using PokemonReviewAPI.Controllers;
using PokemonReviewAPI.interfaces;
using PokemonReviewAPI.Mappers;
using PokemonReviewAPI.Models.Dto;
using PokemonReviewAPI.Models.Entities;
using PokemonReviewAPI.UnitTests.Builders;

namespace PokemonReviewAPI.UnitTests.Controllers;

public class CategoryControllerTests
{
    private readonly Mock<ICategoryRepository> _repository = new();
    private readonly CategoryMapper _categoryMapper = new();
    private readonly PokemonMapper _pokemonMapper = new();

    private CategoryController CreateController() =>
        new(_repository.Object, _categoryMapper, _pokemonMapper);

    [Fact]
    public void GetCategories_WhenEmpty_ReturnsOkWithEmptyList()
    {
        _repository.Setup(r => r.GetCategories()).Returns(new List<Category>());

        var result = CreateController().GetCategories();

        var ok = Assert.IsType<OkObjectResult>(result);
        var dtos = Assert.IsType<List<CategoryDto>>(ok.Value);
        Assert.Empty(dtos);
    }

    [Fact]
    public void GetCategories_ReturnsMappedList()
    {
        _repository.Setup(r => r.GetCategories()).Returns(new List<Category>
        {
            EntityBuilders.Category(1, "Electric"),
            EntityBuilders.Category(2, "Water"),
        });

        var result = CreateController().GetCategories();

        var ok = Assert.IsType<OkObjectResult>(result);
        var dtos = Assert.IsType<List<CategoryDto>>(ok.Value);
        Assert.Equal(new[] { "Electric", "Water" }, dtos.Select(d => d.Name));
    }

    [Fact]
    public void GetCategory_WhenMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.CategoryExist(9)).Returns(false);

        var result = CreateController().GetCategory(9);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Not Found", notFound.Value);
    }

    [Fact]
    public void GetCategory_WhenExists_ReturnsMappedDto()
    {
        _repository.Setup(r => r.CategoryExist(9)).Returns(true);
        _repository.Setup(r => r.GetCategory(9)).Returns(EntityBuilders.Category(9, "Fire"));

        var result = CreateController().GetCategory(9);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<CategoryDto>(ok.Value);
        Assert.Equal("Fire", dto.Name);
    }

    [Fact]
    public void GetPokemonByCategory_WhenCategoryMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.CategoryExist(3)).Returns(false);

        var result = CreateController().GetPokemonByCategory(3);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Not found", notFound.Value);
    }

    [Fact]
    public void GetPokemonByCategory_WhenExists_ReturnsMappedPokemons()
    {
        _repository.Setup(r => r.CategoryExist(3)).Returns(true);
        _repository.Setup(r => r.GetPokemonByCategory(3)).Returns(new List<Pokemon>
        {
            EntityBuilders.Pokemon(1, "Pikachu"),
            EntityBuilders.Pokemon(2, "Raichu"),
        });

        var result = CreateController().GetPokemonByCategory(3);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dtos = Assert.IsType<List<PokemonDto>>(ok.Value);
        Assert.Equal(new[] { "Pikachu", "Raichu" }, dtos.Select(d => d.Name));
    }

    [Fact]
    public void CreateCategory_WhenDtoIsNull_ReturnsBadRequest()
    {
        var result = CreateController().CreateCategory(null!);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public void CreateCategory_WhenNameDuplicatesIgnoringCase_ReturnsBadRequest()
    {
        _repository.Setup(r => r.GetCategories()).Returns(new List<Category> { EntityBuilders.Category(1, "Electric") });

        var result = CreateController().CreateCategory(new CategoryCreateDto { Name = "electric" });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Category already exist", badRequest.Value);
        _repository.Verify(r => r.CreateCategory(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public void CreateCategory_WhenSaveFails_ReturnsBadRequestWithModelStateError()
    {
        var controller = CreateController();
        _repository.Setup(r => r.GetCategories()).Returns(new List<Category>());
        _repository.Setup(r => r.CreateCategory(It.IsAny<Category>())).Returns(false);

        var result = controller.CreateCategory(new CategoryCreateDto { Name = "Grass" });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            e => e.ErrorMessage == "Something went wrong while saving");
    }

    [Fact]
    public void CreateCategory_WhenValid_CreatesAndReturnsOk()
    {
        _repository.Setup(r => r.GetCategories()).Returns(new List<Category>());
        _repository.Setup(r => r.CreateCategory(It.IsAny<Category>())).Returns(true);

        var result = CreateController().CreateCategory(new CategoryCreateDto { Name = "Grass" });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("sucessfully created", ok.Value);
        _repository.Verify(r => r.CreateCategory(It.Is<Category>(c => c.Name == "Grass")), Times.Once);
    }

    [Fact]
    public void UpdateCategory_WhenMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.CategoryExist(1)).Returns(false);

        var result = CreateController().UpdateCategory(1, new CategoryCreateDto { Name = "Fire" });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Category not found", notFound.Value);
    }

    [Fact]
    public void UpdateCategory_WhenAnotherCategoryUsesTheName_ReturnsBadRequest()
    {
        _repository.Setup(r => r.CategoryExist(1)).Returns(true);
        _repository.Setup(r => r.GetCategory(1)).Returns(EntityBuilders.Category(1, "Electric"));
        _repository.Setup(r => r.GetCategories()).Returns(new List<Category>
        {
            EntityBuilders.Category(1, "Electric"),
            EntityBuilders.Category(2, "Fire"),
        });

        var result = CreateController().UpdateCategory(1, new CategoryCreateDto { Name = "fire" });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Category already exist", badRequest.Value);
    }

    [Fact]
    public void UpdateCategory_WhenValid_UpdatesAndReturnsOk()
    {
        _repository.Setup(r => r.CategoryExist(1)).Returns(true);
        _repository.Setup(r => r.GetCategory(1)).Returns(EntityBuilders.Category(1, "Electric"));
        _repository.Setup(r => r.GetCategories()).Returns(new List<Category> { EntityBuilders.Category(1, "Electric") });
        _repository.Setup(r => r.UpdateCategory(It.IsAny<Category>())).Returns(true);

        var result = CreateController().UpdateCategory(1, new CategoryCreateDto { Name = "Thunder" });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Successfully updated", ok.Value);
        _repository.Verify(r => r.UpdateCategory(It.Is<Category>(c => c.Id == 1 && c.Name == "Thunder")), Times.Once);
    }

    [Fact]
    public void DeleteCategory_WhenMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.CategoryExist(4)).Returns(false);

        var result = CreateController().DeleteCategory(4);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Category not found", notFound.Value);
    }

    [Fact]
    public void DeleteCategory_WhenValid_DeletesAndReturnsOk()
    {
        var category = EntityBuilders.Category(4, "Fire");
        _repository.Setup(r => r.CategoryExist(4)).Returns(true);
        _repository.Setup(r => r.GetCategory(4)).Returns(category);
        _repository.Setup(r => r.DeleteCategory(category)).Returns(true);

        var result = CreateController().DeleteCategory(4);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Successfully deleted", ok.Value);
        _repository.Verify(r => r.DeleteCategory(category), Times.Once);
    }

    [Fact]
    public void UpdateCategory_WhenDtoIsNull_ReturnsBadRequest()
    {
        var result = CreateController().UpdateCategory(1, null!);

        Assert.IsType<BadRequestObjectResult>(result);
        _repository.Verify(r => r.CategoryExist(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void UpdateCategory_WhenSaveFails_ReturnsBadRequestWithModelStateError()
    {
        var controller = CreateController();
        _repository.Setup(r => r.CategoryExist(1)).Returns(true);
        _repository.Setup(r => r.GetCategory(1)).Returns(EntityBuilders.Category(1, "Electric"));
        _repository.Setup(r => r.GetCategories()).Returns(new List<Category> { EntityBuilders.Category(1, "Electric") });
        _repository.Setup(r => r.UpdateCategory(It.IsAny<Category>())).Returns(false);

        var result = controller.UpdateCategory(1, new CategoryCreateDto { Name = "Thunder" });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            e => e.ErrorMessage == "Something went wrong while saving");
    }

    [Fact]
    public void DeleteCategory_WhenSaveFails_ReturnsBadRequestWithModelStateError()
    {
        var controller = CreateController();
        var category = EntityBuilders.Category(4, "Fire");
        _repository.Setup(r => r.CategoryExist(4)).Returns(true);
        _repository.Setup(r => r.GetCategory(4)).Returns(category);
        _repository.Setup(r => r.DeleteCategory(category)).Returns(false);

        var result = controller.DeleteCategory(4);

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            e => e.ErrorMessage == "Something went wrong while saving");
    }

    [Fact]
    public void UpdateCategory_WhenModelStateHasError_ReturnsBadRequestWithoutTouchingRepository()
    {
        var controller = CreateController();
        controller.ModelState.AddModelError("", "invalid");

        var result = controller.UpdateCategory(1, new CategoryCreateDto { Name = "Thunder" });

        Assert.IsType<BadRequestObjectResult>(result);
        _repository.Verify(r => r.CategoryExist(It.IsAny<int>()), Times.Never);
        _repository.Verify(r => r.UpdateCategory(It.IsAny<Category>()), Times.Never);
    }
}
