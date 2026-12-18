using Microsoft.AspNetCore.Mvc;
using Moq;
using PokemonReviewAPI.Controllers;
using PokemonReviewAPI.interfaces;
using PokemonReviewAPI.Mappers;
using PokemonReviewAPI.Models.Common;
using PokemonReviewAPI.Models.Dto;
using PokemonReviewAPI.Models.Entities;
using PokemonReviewAPI.UnitTests.Builders;

namespace PokemonReviewAPI.UnitTests.Controllers;

public class PokemonControllerTests
{
    private readonly Mock<IPokemonRepository> _repository = new();
    private readonly PokemonMapper _mapper = new();

    private PokemonController CreateController() => new(_repository.Object, _mapper);

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 51)]
    public void GetPokemons_WhenPagingIsInvalid_ReturnsBadRequest(int pageNumber, int pageSize)
    {
        var result = CreateController().GetPokemons(pageNumber, pageSize);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("pageNumber must be >= 1 and pageSize must be between 1 and 50.", badRequest.Value);
    }

    [Fact]
    public void GetPokemons_WhenValid_ReturnsPagedDtoWithMappedItems()
    {
        _repository.Setup(r => r.GetPage(2, 2)).Returns(new PagedResult<Pokemon>
        {
            Items = new List<Pokemon>
            {
                EntityBuilders.Pokemon(3, "Bulbasaur"),
                EntityBuilders.Pokemon(4, "Charmander"),
            },
            TotalCount = 5,
        });

        var result = CreateController().GetPokemons(2, 2);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<PagedResultDto<PokemonDto>>(ok.Value);
        Assert.Equal(2, dto.PageNumber);
        Assert.Equal(2, dto.PageSize);
        Assert.Equal(5, dto.TotalCount);
        Assert.Equal(3, dto.TotalPages);
        Assert.Equal(new[] { "Bulbasaur", "Charmander" }, dto.Items.Select(i => i.Name));
    }

    [Fact]
    public void GetPokemonByName_WhenMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.GetPokemonByName("missing")).Returns((Pokemon?)null);

        var result = CreateController().GetPokemonByName("missing");

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Pokemon not found", notFound.Value);
    }

    [Fact]
    public void GetPokemonByName_WhenExists_ReturnsMappedDto()
    {
        _repository.Setup(r => r.GetPokemonByName("Pikachu")).Returns(EntityBuilders.Pokemon(1, "Pikachu"));

        var result = CreateController().GetPokemonByName("Pikachu");

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<PokemonDto>(ok.Value);
        Assert.Equal(1, dto.Id);
        Assert.Equal("Pikachu", dto.Name);
    }

    [Fact]
    public void GetPokemon_WhenMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.PokemonExist(99)).Returns(false);

        var result = CreateController().GetPokemon(99);

        Assert.IsType<NotFoundResult>(result);
        _repository.Verify(r => r.GetPokemonById(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void GetPokemon_WhenExists_ReturnsMappedDto()
    {
        _repository.Setup(r => r.PokemonExist(1)).Returns(true);
        _repository.Setup(r => r.GetPokemonById(1)).Returns(EntityBuilders.Pokemon(1, "Pikachu"));

        var result = CreateController().GetPokemon(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<PokemonDto>(ok.Value);
        Assert.Equal("Pikachu", dto.Name);
    }

    [Fact]
    public void GetPokemonRatings_ReturnsRepositoryValue()
    {
        _repository.Setup(r => r.GetPokemonRating(1)).Returns(8.5m);

        var result = CreateController().GetPokemonRatings(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(8.5m, ok.Value);
    }

    [Fact]
    public void CreatePokemon_WhenDtoIsNull_ReturnsBadRequest()
    {
        var result = CreateController().CreatePokemon(1, null!);

        Assert.IsType<BadRequestObjectResult>(result);
        _repository.Verify(r => r.CategoryExist(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void GetPokemon_WhenModelStateHasError_ReturnsBadRequest()
    {
        var controller = CreateController();
        _repository.Setup(r => r.PokemonExist(1)).Returns(true);
        _repository.Setup(r => r.GetPokemonById(1)).Returns(EntityBuilders.Pokemon(1, "Pikachu"));
        controller.ModelState.AddModelError("", "invalid");

        var result = controller.GetPokemon(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void CreatePokemon_WhenNameDuplicatesIgnoringCaseAndWhitespace_ReturnsBadRequest()
    {
        _repository.Setup(r => r.CategoryExist(1)).Returns(true);
        _repository.Setup(r => r.GetPokemons()).Returns(new List<Pokemon> { EntityBuilders.Pokemon(1, "Pikachu") });

        var result = CreateController().CreatePokemon(1, new PokemonCreateDto { Name = "  pikachu  " });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Pokemon already exist", badRequest.Value);
        _repository.Verify(r => r.CreatePokemon(It.IsAny<int>(), It.IsAny<Pokemon>()), Times.Never);
    }

    [Fact]
    public void CreatePokemon_WhenRepositorySaveFails_ReturnsBadRequestWithModelStateError()
    {
        var controller = CreateController();
        _repository.Setup(r => r.CategoryExist(1)).Returns(true);
        _repository.Setup(r => r.GetPokemons()).Returns(new List<Pokemon>());
        _repository.Setup(r => r.CreatePokemon(It.IsAny<int>(), It.IsAny<Pokemon>())).Returns(false);

        var result = controller.CreatePokemon(1, new PokemonCreateDto { Name = "Eevee" });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            e => e.ErrorMessage == "Something went wrong while saving");
    }

    [Fact]
    public void CreatePokemon_WhenValid_PassesMappedEntityAndCategoryIdToRepository()
    {
        Pokemon? created = null;
        _repository.Setup(r => r.CategoryExist(3)).Returns(true);
        _repository.Setup(r => r.GetPokemons()).Returns(new List<Pokemon>());
        _repository
            .Setup(r => r.CreatePokemon(3, It.IsAny<Pokemon>()))
            .Callback<int, Pokemon>((_, pokemon) => created = pokemon)
            .Returns(true);

        var result = CreateController().CreatePokemon(3, new PokemonCreateDto { Name = "Eevee", Picture = "eevee.png" });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("sucessfully created", ok.Value);
        Assert.NotNull(created);
        Assert.Equal("Eevee", created!.Name);
        Assert.Equal("eevee.png", created.Picture);
    }

    [Fact]
    public void CreatePokemon_WhenCategoryMissing_ReturnsNotFoundWithoutCreating()
    {
        _repository.Setup(r => r.CategoryExist(3)).Returns(false);

        var result = CreateController().CreatePokemon(3, new PokemonCreateDto { Name = "Eevee" });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Category not found", notFound.Value);
        _repository.Verify(r => r.GetPokemons(), Times.Never);
        _repository.Verify(r => r.CreatePokemon(It.IsAny<int>(), It.IsAny<Pokemon>()), Times.Never);
    }

    [Fact]
    public void UpdatePokemon_WhenDtoIsNull_ReturnsBadRequest()
    {
        var result = CreateController().UpdatePokemon(1, null!);

        Assert.IsType<BadRequestObjectResult>(result);
        _repository.Verify(r => r.PokemonExist(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void UpdatePokemon_WhenMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.PokemonExist(42)).Returns(false);

        var result = CreateController().UpdatePokemon(42, new PokemonCreateDto { Name = "Eevee" });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Pokemon not found", notFound.Value);
    }

    [Fact]
    public void UpdatePokemon_WhenAnotherPokemonUsesTheName_ReturnsBadRequest()
    {
        _repository.Setup(r => r.PokemonExist(1)).Returns(true);
        _repository.Setup(r => r.GetPokemonById(1)).Returns(EntityBuilders.Pokemon(1, "Pikachu"));
        _repository.Setup(r => r.GetPokemons()).Returns(new List<Pokemon>
        {
            EntityBuilders.Pokemon(1, "Pikachu"),
            EntityBuilders.Pokemon(2, "Eevee"),
        });

        var result = CreateController().UpdatePokemon(1, new PokemonCreateDto { Name = "eevee" });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Pokemon already exist", badRequest.Value);
        _repository.Verify(r => r.UpdatePokemon(It.IsAny<Pokemon>()), Times.Never);
    }

    [Fact]
    public void UpdatePokemon_WhenValid_UpdatesAndReturnsOk()
    {
        _repository.Setup(r => r.PokemonExist(1)).Returns(true);
        _repository.Setup(r => r.GetPokemonById(1)).Returns(EntityBuilders.Pokemon(1, "Pikachu"));
        _repository.Setup(r => r.GetPokemons()).Returns(new List<Pokemon> { EntityBuilders.Pokemon(1, "Pikachu") });
        _repository.Setup(r => r.UpdatePokemon(It.IsAny<Pokemon>())).Returns(true);

        var result = CreateController().UpdatePokemon(1, new PokemonCreateDto { Name = "Raichu", Picture = "raichu.png" });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Successfully updated", ok.Value);
        _repository.Verify(
            r => r.UpdatePokemon(It.Is<Pokemon>(p => p.Id == 1 && p.Name == "Raichu" && p.Picture == "raichu.png")),
            Times.Once);
    }

    [Fact]
    public void UpdatePokemon_WhenSaveFails_ReturnsBadRequestWithModelStateError()
    {
        var controller = CreateController();
        _repository.Setup(r => r.PokemonExist(1)).Returns(true);
        _repository.Setup(r => r.GetPokemonById(1)).Returns(EntityBuilders.Pokemon(1, "Pikachu"));
        _repository.Setup(r => r.GetPokemons()).Returns(new List<Pokemon> { EntityBuilders.Pokemon(1, "Pikachu") });
        _repository.Setup(r => r.UpdatePokemon(It.IsAny<Pokemon>())).Returns(false);

        var result = controller.UpdatePokemon(1, new PokemonCreateDto { Name = "Raichu" });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            e => e.ErrorMessage == "Something went wrong while saving");
    }

    [Fact]
    public void DeletePokemon_WhenMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.PokemonExist(7)).Returns(false);

        var result = CreateController().DeletePokemon(7);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Pokemon not found", notFound.Value);
    }

    [Fact]
    public void DeletePokemon_WhenValid_DeletesAndReturnsOk()
    {
        var pokemon = EntityBuilders.Pokemon(7, "Eevee");
        _repository.Setup(r => r.PokemonExist(7)).Returns(true);
        _repository.Setup(r => r.GetPokemonById(7)).Returns(pokemon);
        _repository.Setup(r => r.DeletePokemon(pokemon)).Returns(true);

        var result = CreateController().DeletePokemon(7);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Successfully deleted", ok.Value);
        _repository.Verify(r => r.DeletePokemon(pokemon), Times.Once);
    }

    [Fact]
    public void DeletePokemon_WhenSaveFails_ReturnsBadRequest()
    {
        var controller = CreateController();
        _repository.Setup(r => r.PokemonExist(7)).Returns(true);
        _repository.Setup(r => r.GetPokemonById(7)).Returns(EntityBuilders.Pokemon(7, "Eevee"));
        _repository.Setup(r => r.DeletePokemon(It.IsAny<Pokemon>())).Returns(false);

        var result = controller.DeletePokemon(7);

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            e => e.ErrorMessage == "Something went wrong while saving");
    }
}
