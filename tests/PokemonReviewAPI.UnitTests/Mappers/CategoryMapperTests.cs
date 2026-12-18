using PokemonReviewAPI.Mappers;
using PokemonReviewAPI.Models.Dto;
using PokemonReviewAPI.UnitTests.Builders;

namespace PokemonReviewAPI.UnitTests.Mappers;

public class CategoryMapperTests
{
    private readonly CategoryMapper _mapper = new();

    [Fact]
    public void CategoryDto_MapsIdAndName()
    {
        var dto = _mapper.categoryDto(EntityBuilders.Category(4, "Fire"));

        Assert.Equal(4, dto.Id);
        Assert.Equal("Fire", dto.Name);
    }

    [Fact]
    public void ToDtoList_PreservesOrderAndCount()
    {
        var dtos = _mapper.ToDtoList(new[]
        {
            EntityBuilders.Category(1, "Electric"),
            EntityBuilders.Category(2, "Water"),
        });

        Assert.Equal(2, dtos.Count);
        Assert.Equal(new[] { "Electric", "Water" }, dtos.Select(d => d.Name));
    }

    [Fact]
    public void ToEntity_IgnoresId()
    {
        var entity = _mapper.ToEntity(new CategoryCreateDto { Name = "Grass" });

        Assert.Equal(0, entity.Id);
        Assert.Equal("Grass", entity.Name);
    }

    [Fact]
    public void Update_ChangesNameButKeepsId()
    {
        var entity = EntityBuilders.Category(4, "Old");

        _mapper.Update(new CategoryCreateDto { Name = "New" }, entity);

        Assert.Equal(4, entity.Id);
        Assert.Equal("New", entity.Name);
    }
}
