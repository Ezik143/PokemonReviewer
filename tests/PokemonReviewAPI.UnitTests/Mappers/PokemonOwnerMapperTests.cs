using PokemonReviewAPI.Mappers;
using PokemonReviewAPI.Models.Dto;
using PokemonReviewAPI.Models.Entities;

namespace PokemonReviewAPI.UnitTests.Mappers;

public class PokemonOwnerMapperTests
{
    private readonly PokemonOwnerMapper _mapper = new();

    [Fact]
    public void ToDto_MapsCompositeIds()
    {
        var dto = _mapper.ToDto(new PokemonOwner { PokemonId = 2, OwnerId = 5 });

        Assert.Equal(2, dto.PokemonId);
        Assert.Equal(5, dto.OwnerId);
    }

    [Fact]
    public void ToEntity_MapsCompositeIds_AndLeavesNavigationsNull()
    {
        var entity = _mapper.ToEntity(new PokemonOwnerDto { PokemonId = 3, OwnerId = 4 });

        Assert.Equal(3, entity.PokemonId);
        Assert.Equal(4, entity.OwnerId);
        Assert.Null(entity.Pokemon);
        Assert.Null(entity.Owner);
    }
}
