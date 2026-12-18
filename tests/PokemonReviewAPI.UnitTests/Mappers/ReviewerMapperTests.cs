using PokemonReviewAPI.Mappers;
using PokemonReviewAPI.Models.Dto;
using PokemonReviewAPI.UnitTests.Builders;

namespace PokemonReviewAPI.UnitTests.Mappers;

public class ReviewerMapperTests
{
    private readonly ReviewerMapper _mapper = new();

    [Fact]
    public void ToDto_MapsIdAndNames()
    {
        var dto = _mapper.ToDto(EntityBuilders.Reviewer(3, "Brock", "Harrison"));

        Assert.Equal(3, dto.Id);
        Assert.Equal("Brock", dto.FirstName);
        Assert.Equal("Harrison", dto.LastName);
    }

    [Fact]
    public void ToDtoList_PreservesOrderAndCount()
    {
        var dtos = _mapper.ToDtoList(new[] { EntityBuilders.Reviewer(1), EntityBuilders.Reviewer(2) });

        Assert.Equal(new[] { 1, 2 }, dtos.Select(d => d.Id));
    }

    [Fact]
    public void ToEntity_IgnoresIdAndReviews()
    {
        var entity = _mapper.toEntity(new ReviewerCreateDto { FirstName = "Tracey", LastName = "Sketchit" });

        Assert.Equal(0, entity.Id);
        Assert.Equal("Tracey", entity.FirstName);
        Assert.Empty(entity.Reviews);
    }

    [Fact]
    public void Update_ChangesNamesButKeepsId()
    {
        var entity = EntityBuilders.Reviewer(8, "Old", "Name");

        _mapper.Update(new ReviewerCreateDto { FirstName = "New", LastName = "Name" }, entity);

        Assert.Equal(8, entity.Id);
        Assert.Equal("New", entity.FirstName);
    }
}
