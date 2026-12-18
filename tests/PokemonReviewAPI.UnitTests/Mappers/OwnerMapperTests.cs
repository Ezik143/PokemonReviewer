using PokemonReviewAPI.Mappers;
using PokemonReviewAPI.Models.Dto;
using PokemonReviewAPI.UnitTests.Builders;

namespace PokemonReviewAPI.UnitTests.Mappers;

public class OwnerMapperTests
{
    private readonly OwnerMapper _mapper = new();

    [Fact]
    public void ToDto_MapsScalarFields()
    {
        var dto = _mapper.ToDto(EntityBuilders.Owner(5, "Brock", "Harrison", "Pewter", 3));

        Assert.Equal(5, dto.Id);
        Assert.Equal("Brock", dto.FirstName);
        Assert.Equal("Harrison", dto.LastName);
        Assert.Equal("Pewter", dto.Gym);
        Assert.Equal(3, dto.CountryId);
    }

    [Fact]
    public void ToDtoList_PreservesOrderAndCount()
    {
        var dtos = _mapper.ToDtoList(new[] { EntityBuilders.Owner(1), EntityBuilders.Owner(2) });

        Assert.Equal(new[] { 1, 2 }, dtos.Select(d => d.Id));
    }

    [Fact]
    public void ToEntity_IgnoresIdAndNavigation()
    {
        var entity = _mapper.toEntity(new OwnerCreateDto
        {
            FirstName = "Misty",
            LastName = "Waterflower",
            Gym = "Cerulean",
            CountryId = 2,
        });

        Assert.Equal(0, entity.Id);
        Assert.Equal("Misty", entity.FirstName);
        Assert.Equal(2, entity.CountryId);
        Assert.Null(entity.Country);
    }

    [Fact]
    public void Update_ChangesFieldsButKeepsId()
    {
        var entity = EntityBuilders.Owner(9, "Old", "Name", "Old Gym", 1);

        _mapper.Update(new OwnerCreateDto
        {
            FirstName = "New",
            LastName = "Name",
            Gym = "New Gym",
            CountryId = 4,
        }, entity);

        Assert.Equal(9, entity.Id);
        Assert.Equal("New", entity.FirstName);
        Assert.Equal("New Gym", entity.Gym);
        Assert.Equal(4, entity.CountryId);
    }
}
