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
        var dto = _mapper.ToDto(EntityBuilders.Review(3, pokemonId: 7, reviewerId: 9, rating: 8m, title: "Great"));

        Assert.Equal(3, dto.Id);
        Assert.Equal("Great", dto.Title);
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
    public void ToDto_TextIsAlwaysEmpty_BecauseTheEntityHasNoTextMember()
    {
        var dto = _mapper.ToDto(EntityBuilders.Review());

        Assert.Equal(string.Empty, dto.Text);
    }

    [Fact]
    public void ToDtoList_PreservesOrderAndCount()
    {
        var dtos = _mapper.ToDtoList(new[] { EntityBuilders.Review(1), EntityBuilders.Review(2) });

        Assert.Equal(2, dtos.Count);
        Assert.Equal(new[] { 1, 2 }, dtos.Select(d => d.Id));
    }

    [Fact]
    public void ToEntity_DoesNotSetTitle_BecauseTheDtoCarriesTextInstead()
    {
        var entity = _mapper.toEntity(new ReviewCreateDto
        {
            Text = "Nice",
            Rating = 7m,
            PokemonId = 2,
            ReviewerId = 3,
        });

        Assert.Equal(string.Empty, entity.Title);
        Assert.Equal(7m, entity.Rating);
        Assert.Equal(2, entity.PokemonId);
        Assert.Equal(3, entity.ReviewerId);
    }

    [Fact]
    public void Update_ChangesMappedMembers_ButLeavesTitleUntouched()
    {
        var entity = EntityBuilders.Review(title: "Original", rating: 4m);

        _mapper.Update(new ReviewCreateDto
        {
            Text = "Updated text",
            Rating = 9m,
            PokemonId = 5,
            ReviewerId = 6,
        }, entity);

        Assert.Equal(9m, entity.Rating);
        Assert.Equal("Original", entity.Title);
        Assert.Equal(5, entity.PokemonId);
        Assert.Equal(6, entity.ReviewerId);
    }
}
