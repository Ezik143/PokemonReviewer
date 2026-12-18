using PokemonReviewAPI.Mappers;
using PokemonReviewAPI.Models.Dto;
using PokemonReviewAPI.UnitTests.Builders;

namespace PokemonReviewAPI.UnitTests.Mappers;

public class CountryMapperTests
{
    private readonly CountryMapper _mapper = new();

    [Fact]
    public void ToDto_MapsIdAndName()
    {
        var dto = _mapper.ToDto(EntityBuilders.Country(2, "Japan"));

        Assert.Equal(2, dto.Id);
        Assert.Equal("Japan", dto.Name);
    }

    [Fact]
    public void ToDtoList_PreservesOrderAndCount()
    {
        var dtos = _mapper.ToDtoList(new[] { EntityBuilders.Country(1, "Japan"), EntityBuilders.Country(2, "Kanto") });

        Assert.Equal(new[] { "Japan", "Kanto" }, dtos.Select(d => d.Name));
    }

    [Fact]
    public void ToEntity_IgnoresId()
    {
        var entity = _mapper.toEntitiy(new CountryCreateDto { Name = "Johto" });

        Assert.Equal(0, entity.Id);
        Assert.Equal("Johto", entity.Name);
    }

    [Fact]
    public void Update_ChangesNameButKeepsId()
    {
        var entity = EntityBuilders.Country(3, "Old");

        _mapper.Update(new CountryCreateDto { Name = "New" }, entity);

        Assert.Equal(3, entity.Id);
        Assert.Equal("New", entity.Name);
    }
}
