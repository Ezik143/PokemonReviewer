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

public class OwnerControllerTests
{
    private readonly Mock<IOwnerRepository> _ownerRepository = new();
    private readonly Mock<IPokemonRepository> _pokemonRepository = new();
    private readonly Mock<ICountryRepository> _countryRepository = new();
    private readonly OwnerMapper _ownerMapper = new();
    private readonly PokemonMapper _pokemonMapper = new();

    private OwnerController CreateController() => new(
        _ownerRepository.Object,
        _ownerMapper,
        _pokemonMapper,
        _pokemonRepository.Object,
        _countryRepository.Object);

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 51)]
    public void GetOwners_WhenPagingIsInvalid_ReturnsBadRequest(int pageNumber, int pageSize)
    {
        var result = CreateController().GetOwners(pageNumber, pageSize);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("pageNumber must be >= 1 and pageSize must be between 1 and 50.", badRequest.Value);
    }

    [Fact]
    public void GetOwners_WhenValid_ReturnsPagedDtoWithMappedItems()
    {
        _ownerRepository.Setup(r => r.GetPage(1, 10)).Returns(new PagedResult<Owner>
        {
            Items = new List<Owner> { EntityBuilders.Owner(1, "Ash"), EntityBuilders.Owner(2, "Misty") },
            TotalCount = 2,
        });

        var result = CreateController().GetOwners();

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<PagedResultDto<OwnerDto>>(ok.Value);
        Assert.Equal(2, dto.TotalCount);
        Assert.Equal(new[] { "Ash", "Misty" }, dto.Items.Select(i => i.FirstName));
    }

    [Fact]
    public void GetOwnerById_WhenMissing_ReturnsNotFound()
    {
        _ownerRepository.Setup(r => r.OwnerExist(9)).Returns(false);

        var result = CreateController().GetOwnerById(9);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Owner not found", notFound.Value);
    }

    [Fact]
    public void GetOwnerById_WhenExists_ReturnsMappedDto()
    {
        _ownerRepository.Setup(r => r.OwnerExist(9)).Returns(true);
        _ownerRepository.Setup(r => r.GetOwnerById(9)).Returns(EntityBuilders.Owner(9, "Brock"));

        var result = CreateController().GetOwnerById(9);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<OwnerDto>(ok.Value);
        Assert.Equal("Brock", dto.FirstName);
    }

    [Fact]
    public void GetOwnersofPokemon_WhenPokemonMissing_ReturnsNotFound()
    {
        _pokemonRepository.Setup(r => r.PokemonExist(2)).Returns(false);

        var result = CreateController().GetOwnersofPokemon(2);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Pokemon not found", notFound.Value);
    }

    [Fact]
    public void GetOwnersofPokemon_WhenExists_ReturnsMappedOwners()
    {
        _pokemonRepository.Setup(r => r.PokemonExist(2)).Returns(true);
        _ownerRepository.Setup(r => r.GetOwnersofPokemon(2)).Returns(new List<Owner> { EntityBuilders.Owner(1) });

        var result = CreateController().GetOwnersofPokemon(2);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dtos = Assert.IsType<List<OwnerDto>>(ok.Value);
        var owner = Assert.Single(dtos);
        Assert.Equal(1, owner.Id);
        Assert.Equal("Ash", owner.FirstName);
        Assert.Equal("Ketchum", owner.LastName);
        Assert.Equal(1, owner.CountryId);
    }

    [Fact]
    public void GetPokemonByOwner_WhenOwnerMissing_ReturnsNotFound()
    {
        _ownerRepository.Setup(r => r.OwnerExist(4)).Returns(false);

        var result = CreateController().GetPokemonByOwner(4);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Owner not found", notFound.Value);
    }

    [Fact]
    public void GetPokemonByOwner_WhenExists_ReturnsMappedPokemons()
    {
        _ownerRepository.Setup(r => r.OwnerExist(4)).Returns(true);
        _ownerRepository.Setup(r => r.GetPokemonByOwner(4)).Returns(new List<Pokemon> { EntityBuilders.Pokemon(1), EntityBuilders.Pokemon(2) });

        var result = CreateController().GetPokemonByOwner(4);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dtos = Assert.IsType<List<PokemonDto>>(ok.Value);
        Assert.Equal(2, dtos.Count);
    }

    [Fact]
    public void CreateOwner_WhenDtoIsNull_ReturnsBadRequest()
    {
        var result = CreateController().CreateOwner(null!);

        Assert.IsType<BadRequestObjectResult>(result);
        _countryRepository.Verify(r => r.CountryExist(It.IsAny<int>()), Times.Never);
        _ownerRepository.Verify(r => r.CreateOwner(It.IsAny<Owner>()), Times.Never);
    }

    [Fact]
    public void CreateOwner_WhenSaveFails_ReturnsBadRequestWithModelStateError()
    {
        var controller = CreateController();
        _countryRepository.Setup(r => r.CountryExist(5)).Returns(true);
        _ownerRepository.Setup(r => r.CreateOwner(It.IsAny<Owner>())).Returns(false);

        var result = controller.CreateOwner(new OwnerCreateDto { FirstName = "Ash", LastName = "Ketchum", CountryId = 5 });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            e => e.ErrorMessage == "Something went wrong while saving");
    }

    [Fact]
    public void CreateOwner_WhenCountryMissing_ReturnsNotFound()
    {
        _countryRepository.Setup(r => r.CountryExist(5)).Returns(false);

        var result = CreateController().CreateOwner(new OwnerCreateDto { FirstName = "Ash", LastName = "Ketchum", CountryId = 5 });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Country not found", notFound.Value);
        _ownerRepository.Verify(r => r.CreateOwner(It.IsAny<Owner>()), Times.Never);
    }

    [Fact]
    public void CreateOwner_WhenValid_SetsCountryIdAndReturnsOk()
    {
        Owner? created = null;
        _countryRepository.Setup(r => r.CountryExist(5)).Returns(true);
        _ownerRepository
            .Setup(r => r.CreateOwner(It.IsAny<Owner>()))
            .Callback<Owner>(owner => created = owner)
            .Returns(true);

        var result = CreateController().CreateOwner(new OwnerCreateDto
        {
            FirstName = "Ash",
            LastName = "Ketchum",
            Gym = "Pallet",
            CountryId = 5,
        });

        Assert.NotNull(created);
        Assert.Equal(5, created!.CountryId);
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Successfully created", ok.Value);
    }

    [Fact]
    public void UpdateOwner_WhenDtoIsNull_ReturnsBadRequest()
    {
        var result = CreateController().UpdateOwner(1, null!);

        Assert.IsType<BadRequestObjectResult>(result);
        _ownerRepository.Verify(r => r.OwnerExist(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void UpdateOwner_WhenOwnerMissing_ReturnsNotFound()
    {
        _ownerRepository.Setup(r => r.OwnerExist(1)).Returns(false);

        var result = CreateController().UpdateOwner(1, new OwnerCreateDto { FirstName = "Ash", LastName = "Ketchum", CountryId = 5 });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Owner not found", notFound.Value);
    }

    [Fact]
    public void UpdateOwner_WhenCountryMissing_ReturnsNotFound()
    {
        _ownerRepository.Setup(r => r.OwnerExist(1)).Returns(true);
        _countryRepository.Setup(r => r.CountryExist(5)).Returns(false);

        var result = CreateController().UpdateOwner(1, new OwnerCreateDto { FirstName = "Ash", LastName = "Ketchum", CountryId = 5 });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Country not found", notFound.Value);
    }

    [Fact]
    public void UpdateOwner_WhenValid_UpdatesAndReturnsOk()
    {
        var owner = EntityBuilders.Owner(1);
        _ownerRepository.Setup(r => r.OwnerExist(1)).Returns(true);
        _countryRepository.Setup(r => r.CountryExist(5)).Returns(true);
        _ownerRepository.Setup(r => r.GetOwnerById(1)).Returns(owner);
        _ownerRepository.Setup(r => r.UpdateOwner(owner)).Returns(true);

        var result = CreateController().UpdateOwner(1, new OwnerCreateDto
        {
            FirstName = "Gary",
            LastName = "Oak",
            Gym = "Viridian",
            CountryId = 5,
        });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Successfully updated", ok.Value);
        Assert.Equal("Gary", owner.FirstName);
        Assert.Equal(5, owner.CountryId);
        _ownerRepository.Verify(r => r.UpdateOwner(owner), Times.Once);
    }

    [Fact]
    public void UpdateOwner_WhenSaveFails_ReturnsBadRequestWithModelStateError()
    {
        var controller = CreateController();
        var owner = EntityBuilders.Owner(1);
        _ownerRepository.Setup(r => r.OwnerExist(1)).Returns(true);
        _countryRepository.Setup(r => r.CountryExist(5)).Returns(true);
        _ownerRepository.Setup(r => r.GetOwnerById(1)).Returns(owner);
        _ownerRepository.Setup(r => r.UpdateOwner(owner)).Returns(false);

        var result = controller.UpdateOwner(1, new OwnerCreateDto { FirstName = "Gary", LastName = "Oak", CountryId = 5 });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            e => e.ErrorMessage == "Something went wrong while saving");
    }

    [Fact]
    public void DeleteOwner_WhenMissing_ReturnsNotFound()
    {
        _ownerRepository.Setup(r => r.OwnerExist(8)).Returns(false);

        var result = CreateController().DeleteOwner(8);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Owner not found", notFound.Value);
    }

    [Fact]
    public void DeleteOwner_WhenValid_DeletesAndReturnsOk()
    {
        var owner = EntityBuilders.Owner(8);
        _ownerRepository.Setup(r => r.OwnerExist(8)).Returns(true);
        _ownerRepository.Setup(r => r.GetOwnerById(8)).Returns(owner);
        _ownerRepository.Setup(r => r.DeleteOwner(owner)).Returns(true);

        var result = CreateController().DeleteOwner(8);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Successfully deleted", ok.Value);
        _ownerRepository.Verify(r => r.DeleteOwner(owner), Times.Once);
    }

    [Fact]
    public void DeleteOwner_WhenSaveFails_ReturnsBadRequestWithModelStateError()
    {
        var controller = CreateController();
        var owner = EntityBuilders.Owner(8);
        _ownerRepository.Setup(r => r.OwnerExist(8)).Returns(true);
        _ownerRepository.Setup(r => r.GetOwnerById(8)).Returns(owner);
        _ownerRepository.Setup(r => r.DeleteOwner(owner)).Returns(false);

        var result = controller.DeleteOwner(8);

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            e => e.ErrorMessage == "Something went wrong while saving");
    }
}
