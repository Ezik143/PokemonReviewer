using PokemonReviewAPI.Models.Dto;

namespace PokemonReviewAPI.UnitTests.Models;

public class PagedResultDtoTests
{
    [Fact]
    public void TotalPages_WhenTotalCountIsNotAMultipleOfPageSize_RoundsUp()
    {
        var result = new PagedResultDto<int> { TotalCount = 21, PageSize = 10 };

        Assert.Equal(3, result.TotalPages);
    }

    [Fact]
    public void TotalPages_WhenTotalCountIsAnExactMultiple_DoesNotAddAnExtraPage()
    {
        var result = new PagedResultDto<int> { TotalCount = 20, PageSize = 10 };

        Assert.Equal(2, result.TotalPages);
    }

    [Fact]
    public void TotalPages_WhenThereAreNoItems_IsZero()
    {
        var result = new PagedResultDto<int> { TotalCount = 0, PageSize = 10 };

        Assert.Equal(0, result.TotalPages);
    }

    [Fact]
    public void HasNextPage_OnFirstPageOfMany_IsTrue()
    {
        var result = new PagedResultDto<int> { PageNumber = 1, PageSize = 10, TotalCount = 21 };

        Assert.True(result.HasNextPage);
    }

    [Fact]
    public void HasNextPage_OnLastPage_IsFalse()
    {
        var result = new PagedResultDto<int> { PageNumber = 3, PageSize = 10, TotalCount = 21 };

        Assert.False(result.HasNextPage);
    }

    [Fact]
    public void HasPreviousPage_OnFirstPage_IsFalse()
    {
        var result = new PagedResultDto<int> { PageNumber = 1, PageSize = 10, TotalCount = 21 };

        Assert.False(result.HasPreviousPage);
    }

    [Fact]
    public void HasPreviousPage_OnLaterPage_IsTrue()
    {
        var result = new PagedResultDto<int> { PageNumber = 2, PageSize = 10, TotalCount = 21 };

        Assert.True(result.HasPreviousPage);
    }
}
