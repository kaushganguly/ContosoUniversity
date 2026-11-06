using System.Linq;
using Xunit;

namespace ContosoUniversity.Tests;

public class PaginatedListTests
{
    [Fact]
    public void Create_ReturnsCorrectPageOfItems()
    {
        var source = Enumerable.Range(1, 25).AsQueryable();

        var page = ContosoUniversity.PaginatedList<int>.Create(source, pageIndex: 2, pageSize: 10);

        Assert.Equal(10, page.Count);
        Assert.Equal(11, page.First());
        Assert.Equal(20, page.Last());
    }

    [Fact]
    public void Create_ComputesTotalPages()
    {
        var source = Enumerable.Range(1, 25).AsQueryable();

        var page = ContosoUniversity.PaginatedList<int>.Create(source, pageIndex: 1, pageSize: 10);

        Assert.Equal(3, page.TotalPages);
    }

    [Fact]
    public void HasPreviousPage_IsFalseOnFirstPage()
    {
        var source = Enumerable.Range(1, 25).AsQueryable();

        var page = ContosoUniversity.PaginatedList<int>.Create(source, pageIndex: 1, pageSize: 10);

        Assert.False(page.HasPreviousPage);
        Assert.True(page.HasNextPage);
    }

    [Fact]
    public void HasNextPage_IsFalseOnLastPage()
    {
        var source = Enumerable.Range(1, 25).AsQueryable();

        var page = ContosoUniversity.PaginatedList<int>.Create(source, pageIndex: 3, pageSize: 10);

        Assert.True(page.HasPreviousPage);
        Assert.False(page.HasNextPage);
    }
}
