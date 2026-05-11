using FluentAssertions;
using VMS.SharedKernel;

namespace VMS.UnitTests.SharedKernel;

public class PagedResultTests
{
    [Fact]
    public void TotalPages_ComputesFromTotalCountAndPageSize()
    {
        var page = new PagedResult<int> { TotalCount = 45, PageSize = 10, Page = 1 };

        page.TotalPages.Should().Be(5);
    }

    [Fact]
    public void HasNextPage_IsTrueWhenCurrentPageBeforeLast()
    {
        var page = new PagedResult<int> { TotalCount = 45, PageSize = 10, Page = 2 };

        page.HasNextPage.Should().BeTrue();
        page.HasPreviousPage.Should().BeTrue();
    }

    [Fact]
    public void HasNextPage_IsFalseOnLastPage()
    {
        var page = new PagedResult<int> { TotalCount = 20, PageSize = 10, Page = 2 };

        page.HasNextPage.Should().BeFalse();
        page.HasPreviousPage.Should().BeTrue();
    }
}
