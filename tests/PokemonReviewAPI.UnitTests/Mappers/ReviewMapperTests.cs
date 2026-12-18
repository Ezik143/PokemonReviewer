using PokemonReviewAPI.Mappers;
using PokemonReviewAPI.Models.Dto;
using PokemonReviewAPI.UnitTests.Builders;

namespace PokemonReviewAPI.UnitTests.Mappers;

public class ReviewMapperTests
{
    private readonly ReviewMapper _mapper = new();

    [Fact]
    public void ToDto_MapsMatchingMembers()
    {
        var dto = _mapper.ToDto(EntityBuilders.Review(3, pokemonId: 7, reviewerId: 9, rating: 8m, text: "Great"));

        Assert.Equal(3, dto.Id);
        Assert.Equal("Great", dto.Text);
        Assert.Equal(8, dto.Rating);
        Assert.Equal(7, dto.PokemonId);
        Assert.Equal(9, dto.ReviewerId);
    }

    [Fact]
    public void ToDto_ConvertsDecimalRatingToInt()
    {
        // Pinned: ReviewDto.Rating is int while Review.Rating is decimal.
        var dto = _mapper.ToDto(EntityBuilders.Review(rating: 8.5m));

        Assert.Equal(8, dto.Rating);
    }

    [Fact]
    public void ToDto_MapsText()
    {
        var dto = _mapper.ToDto(EntityBuilders.Review(text: "Great game"));

        Assert.Equal("Great game", dto.Text);
    }

    [Fact]
    public void ToDtoList_PreservesOrderAndCount()
    {
        var dtos = _mapper.ToDtoList(new[] { EntityBuilders.Review(1, text: "First"), EntityBuilders.Review(2, text: "Second") });

        Assert.Equal(2, dtos.Count);
        Assert.Equal(new[] { 1, 2 }, dtos.Select(d => d.Id));
        Assert.Equal(new[] { "First", "Second" }, dtos.Select(d => d.Text));
    }

    [Fact]
    public void ToEntity_MapsText()
    {
        var entity = _mapper.toEntity(new ReviewCreateDto
        {
            Text = "Nice",
            Rating = 7m,
            PokemonId = 2,
            ReviewerId = 3,
        });

        Assert.Equal("Nice", entity.Text);
        Assert.Equal(7m, entity.Rating);
        Assert.Equal(2, entity.PokemonId);
        Assert.Equal(3, entity.ReviewerId);
    }

    [Fact]
    public void ToEntity_DoesNotSetIdOrNavProperties()
    {
        var entity = _mapper.toEntity(new ReviewCreateDto
        {
            Text = "Nice",
            Rating = 7m,
            PokemonId = 2,
            ReviewerId = 3,
        });

        Assert.Equal(0, entity.Id);
        Assert.Null(entity.Pokemon);
        Assert.Null(entity.Reviewer);
    }

    [Fact]
    public void Update_MapsText_AndChangesMappedMembers()
    {
        var entity = EntityBuilders.Review(text: "Original", rating: 4m);

        _mapper.Update(new ReviewCreateDto
        {
            Text = "Updated text",
            Rating = 9m,
            PokemonId = 5,
            ReviewerId = 6,
        }, entity);

        Assert.Equal(9m, entity.Rating);
        Assert.Equal("Updated text", entity.Text);
        Assert.Equal(5, entity.PokemonId);
        Assert.Equal(6, entity.ReviewerId);
    }
}
