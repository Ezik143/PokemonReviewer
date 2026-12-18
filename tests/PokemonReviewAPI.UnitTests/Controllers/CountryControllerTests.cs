using Microsoft.AspNetCore.Mvc;
using Moq;
using PokemonReviewAPI.Controllers;
using PokemonReviewAPI.interfaces;
using PokemonReviewAPI.Mappers;
using PokemonReviewAPI.Models.Dto;
using PokemonReviewAPI.Models.Entities;
using PokemonReviewAPI.UnitTests.Builders;

namespace PokemonReviewAPI.UnitTests.Controllers;

public class CountryControllerTests
{
    private readonly Mock<ICountryRepository> _repository = new();
    private readonly CountryMapper _countryMapper = new();
    private readonly OwnerMapper _ownerMapper = new();

    private CountryController CreateController() =>
        new(_repository.Object, _countryMapper, _ownerMapper);

    [Fact]
    public void GetCountries_ReturnsMappedList()
    {
        _repository.Setup(r => r.GetCountries()).Returns(new List<Country>
        {
            EntityBuilders.Country(1, "Japan"),
            EntityBuilders.Country(2, "Kanto"),
        });

        var result = CreateController().GetCountries();

        var ok = Assert.IsType<OkObjectResult>(result);
        var dtos = Assert.IsType<List<CountryDto>>(ok.Value);
        Assert.Equal(new[] { "Japan", "Kanto" }, dtos.Select(d => d.Name));
    }

    [Fact]
    public void GetCountries_WhenEmpty_ReturnsOkWithEmptyList()
    {
        _repository.Setup(r => r.GetCountries()).Returns(new List<Country>());

        var result = CreateController().GetCountries();

        var ok = Assert.IsType<OkObjectResult>(result);
        var dtos = Assert.IsType<List<CountryDto>>(ok.Value);
        Assert.Empty(dtos);
    }

    [Fact]
    public void GetCountry_WhenMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.CountryExist(9)).Returns(false);

        var result = CreateController().GetCountry(9);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Country not found", notFound.Value);
    }

    [Fact]
    public void GetCountry_WhenExists_ReturnsMappedDto()
    {
        _repository.Setup(r => r.CountryExist(9)).Returns(true);
        _repository.Setup(r => r.GetCountry(9)).Returns(EntityBuilders.Country(9, "Japan"));

        var result = CreateController().GetCountry(9);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<CountryDto>(ok.Value);
        Assert.Equal("Japan", dto.Name);
    }

    [Fact]
    public void GetCountryByOwner_WhenNoCountryFound_ReturnsNotFound()
    {
        _repository.Setup(r => r.GetCountryByOwner(5)).Returns((Country?)null);

        var result = CreateController().GetCountryByOwner(5);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Country not found", notFound.Value);
    }

    [Fact]
    public void GetCountryByOwner_WhenFound_ReturnsMappedDto()
    {
        _repository.Setup(r => r.GetCountryByOwner(5)).Returns(EntityBuilders.Country(1, "Japan"));

        var result = CreateController().GetCountryByOwner(5);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<CountryDto>(ok.Value);
        Assert.Equal(1, dto.Id);
        Assert.Equal("Japan", dto.Name);
    }

    [Fact]
    public void GetOwnersFromCountry_WhenCountryMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.CountryExist(3)).Returns(false);

        var result = CreateController().GetOwnersFromCountry(3);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void GetOwnersFromCountry_WhenExists_ReturnsMappedOwners()
    {
        _repository.Setup(r => r.CountryExist(3)).Returns(true);
        _repository.Setup(r => r.GetOwnersFromCountry(3)).Returns(new List<Owner>
        {
            EntityBuilders.Owner(1),
            EntityBuilders.Owner(2),
        });

        var result = CreateController().GetOwnersFromCountry(3);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dtos = Assert.IsType<List<OwnerDto>>(ok.Value);
        Assert.Equal(2, dtos.Count);
    }

    [Fact]
    public void CreateCountry_WhenDtoIsNull_ReturnsBadRequest()
    {
        var result = CreateController().CreateCountry(null!);

        Assert.IsType<BadRequestObjectResult>(result);
        _repository.Verify(r => r.GetCountries(), Times.Never);
        _repository.Verify(r => r.CreateCountry(It.IsAny<Country>()), Times.Never);
    }

    [Fact]
    public void CreateCountry_WhenNameDuplicatesIgnoringCase_ReturnsBadRequest()
    {
        _repository.Setup(r => r.GetCountries()).Returns(new List<Country> { EntityBuilders.Country(1, "Japan") });

        var result = CreateController().CreateCountry(new CountryCreateDto { Name = "japan" });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("country already exist", badRequest.Value);
        _repository.Verify(r => r.CreateCountry(It.IsAny<Country>()), Times.Never);
    }

    [Fact]
    public void CreateCountry_WhenSaveFails_ReturnsBadRequestWithModelStateError()
    {
        var controller = CreateController();
        _repository.Setup(r => r.GetCountries()).Returns(new List<Country>());
        _repository.Setup(r => r.CreateCountry(It.IsAny<Country>())).Returns(false);

        var result = controller.CreateCountry(new CountryCreateDto { Name = "Johto" });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            e => e.ErrorMessage == "Something went wrong while saving");
    }

    [Fact]
    public void CreateCountry_WhenValid_CreatesAndReturnsOk()
    {
        _repository.Setup(r => r.GetCountries()).Returns(new List<Country>());
        _repository.Setup(r => r.CreateCountry(It.IsAny<Country>())).Returns(true);

        var result = CreateController().CreateCountry(new CountryCreateDto { Name = "Johto" });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Successfully created", ok.Value);
        _repository.Verify(r => r.CreateCountry(It.Is<Country>(c => c.Name == "Johto")), Times.Once);
    }

    [Fact]
    public void UpdateCountry_WhenMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.CountryExist(1)).Returns(false);

        var result = CreateController().UpdateCountry(1, new CountryCreateDto { Name = "Japan" });

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Country not found", notFound.Value);
    }

    [Fact]
    public void UpdateCountry_WhenAnotherCountryUsesTheName_ReturnsBadRequest()
    {
        _repository.Setup(r => r.CountryExist(1)).Returns(true);
        _repository.Setup(r => r.GetCountry(1)).Returns(EntityBuilders.Country(1, "Japan"));
        _repository.Setup(r => r.GetCountries()).Returns(new List<Country>
        {
            EntityBuilders.Country(1, "Japan"),
            EntityBuilders.Country(2, "Kanto"),
        });

        var result = CreateController().UpdateCountry(1, new CountryCreateDto { Name = "kanto" });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("country already exist", badRequest.Value);
    }

    [Fact]
    public void UpdateCountry_WhenValid_UpdatesAndReturnsOk()
    {
        _repository.Setup(r => r.CountryExist(1)).Returns(true);
        _repository.Setup(r => r.GetCountry(1)).Returns(EntityBuilders.Country(1, "Japan"));
        _repository.Setup(r => r.GetCountries()).Returns(new List<Country> { EntityBuilders.Country(1, "Japan") });
        _repository.Setup(r => r.UpdateCountry(It.IsAny<Country>())).Returns(true);

        var result = CreateController().UpdateCountry(1, new CountryCreateDto { Name = "Nippon" });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Successfully updated", ok.Value);
        _repository.Verify(r => r.UpdateCountry(It.Is<Country>(c => c.Id == 1 && c.Name == "Nippon")), Times.Once);
    }

    [Fact]
    public void DeleteCountry_WhenMissing_ReturnsNotFound()
    {
        _repository.Setup(r => r.CountryExist(4)).Returns(false);

        var result = CreateController().DeleteCountry(4);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Country not found", notFound.Value);
    }

    [Fact]
    public void DeleteCountry_WhenValid_DeletesAndReturnsOk()
    {
        var country = EntityBuilders.Country(4, "Japan");
        _repository.Setup(r => r.CountryExist(4)).Returns(true);
        _repository.Setup(r => r.GetCountry(4)).Returns(country);
        _repository.Setup(r => r.DeleteCountry(country)).Returns(true);

        var result = CreateController().DeleteCountry(4);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Successfully deleted", ok.Value);
        _repository.Verify(r => r.DeleteCountry(country), Times.Once);
    }

    [Fact]
    public void UpdateCountry_WhenDtoIsNull_ReturnsBadRequest()
    {
        var result = CreateController().UpdateCountry(1, null!);

        Assert.IsType<BadRequestObjectResult>(result);
        _repository.Verify(r => r.CountryExist(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void UpdateCountry_WhenSaveFails_ReturnsBadRequestWithModelStateError()
    {
        var controller = CreateController();
        _repository.Setup(r => r.CountryExist(1)).Returns(true);
        _repository.Setup(r => r.GetCountry(1)).Returns(EntityBuilders.Country(1, "Japan"));
        _repository.Setup(r => r.GetCountries()).Returns(new List<Country> { EntityBuilders.Country(1, "Japan") });
        _repository.Setup(r => r.UpdateCountry(It.IsAny<Country>())).Returns(false);

        var result = controller.UpdateCountry(1, new CountryCreateDto { Name = "Nippon" });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            e => e.ErrorMessage == "Something went wrong while saving");
    }

    [Fact]
    public void DeleteCountry_WhenSaveFails_ReturnsBadRequestWithModelStateError()
    {
        var controller = CreateController();
        var country = EntityBuilders.Country(4, "Japan");
        _repository.Setup(r => r.CountryExist(4)).Returns(true);
        _repository.Setup(r => r.GetCountry(4)).Returns(country);
        _repository.Setup(r => r.DeleteCountry(country)).Returns(false);

        var result = controller.DeleteCountry(4);

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            e => e.ErrorMessage == "Something went wrong while saving");
    }

    [Fact]
    public void DeleteCountry_WhenModelStateHasError_ReturnsBadRequestWithoutTouchingRepository()
    {
        var controller = CreateController();
        controller.ModelState.AddModelError("", "invalid");

        var result = controller.DeleteCountry(4);

        Assert.IsType<BadRequestObjectResult>(result);
        _repository.Verify(r => r.CountryExist(It.IsAny<int>()), Times.Never);
        _repository.Verify(r => r.DeleteCountry(It.IsAny<Country>()), Times.Never);
    }
}
