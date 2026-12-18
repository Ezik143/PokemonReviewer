using PokemonReviewAPI.Mappers;
using PokemonReviewAPI.Models.Dto;
using PokemonReviewAPI.Models.Entities;
using PokemonReviewAPI.UnitTests.Builders;

namespace PokemonReviewAPI.UnitTests.Mappers;

public class PokemonMapperTests
{
    private readonly PokemonMapper _mapper = new();

    [Fact]
    public void ToDto_MapsIdNameAndPicture()
    {
        var dto = _mapper.ToDto(EntityBuilders.Pokemon(7, "Bulbasaur", "bulbasaur.png"));

        Assert.Equal(7, dto.Id);
        Assert.Equal("Bulbasaur", dto.Name);
        Assert.Equal("bulbasaur.png", dto.Picture);
    }

    [Fact]
    public void ToDtoList_PreservesOrderAndCount()
    {
        var entities = new[]
        {
            EntityBuilders.Pokemon(1, "Pikachu"),
            EntityBuilders.Pokemon(2, "Charmander"),
        };

        var dtos = _mapper.ToDtoList(entities);

        Assert.Equal(2, dtos.Count);
        Assert.Equal(new[] { "Pikachu", "Charmander" }, dtos.Select(d => d.Name));
    }

    [Fact]
    public void ToEntity_IgnoresIdAndNavigationCollections()
    {
        var entity = _mapper.ToEntity(new PokemonCreateDto { Name = "Charmander", Picture = "charmander.png" });

        Assert.Equal(0, entity.Id);
        Assert.Equal("Charmander", entity.Name);
        Assert.Equal("charmander.png", entity.Picture);
        Assert.Empty(entity.Reviews);
        Assert.Empty(entity.PokemonOwners);
        Assert.Empty(entity.PokemonCategories);
    }

    [Fact]
    public void Update_OverwritesFieldsButKeepsIdAndNavigations()
    {
        var entity = EntityBuilders.Pokemon(5, "Old", "old.png");
        entity.PokemonOwners.Add(new PokemonOwner());

        _mapper.Update(new PokemonCreateDto { Name = "New", Picture = "new.png" }, entity);

        Assert.Equal(5, entity.Id);
        Assert.Equal("New", entity.Name);
        Assert.Equal("new.png", entity.Picture);
        Assert.Single(entity.PokemonOwners);
    }
}
