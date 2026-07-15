using System;
using System.Collections.Generic;
using Xunit;

public class PaginatorTests
{
    [Fact]
    public void Page1_ShouldReturnFirstItems()
    {
        var items = new List<int>
        {
            1,2,3,4,5,6,7,8,9
        };

        var result = Paginator.GetPage(items, 1, 3);

        Assert.Equal(new[] { 1, 2, 3 }, result);
    }

    [Fact]
    public void Page2_ShouldReturnNextItems()
    {
        var items = new List<int>
        {
            1,2,3,4,5,6,7,8,9
        };

        var result = Paginator.GetPage(items, 2, 3);

        Assert.Equal(new[] { 4, 5, 6 }, result);
    }

    [Fact]
    public void LastPage_ShouldReturnRemainingItems()
    {
        var items = new List<int>
        {
            1,2,3,4,5,6,7
        };

        var result = Paginator.GetPage(items, 3, 3);

        Assert.Equal(new[] { 7 }, result);
    }

    [Fact]
    public void PageBeyondRange_ShouldReturnEmptyList()
    {
        var items = new List<int>
        {
            1,2,3
        };

        var result = Paginator.GetPage(items, 5, 2);

        Assert.Empty(result);
    }

    [Fact]
    public void GenericType_ShouldWork()
    {
        var items = new List<string>
        {
            "A","B","C","D"
        };

        var result = Paginator.GetPage(items, 2, 2);

        Assert.Equal(new[] { "C", "D" }, result);
    }

    [Fact]
    public void EmptyList_ShouldReturnEmptyList()
    {
        var result = Paginator.GetPage(
            new List<int>(),
            1,
            5);

        Assert.Empty(result);
    }

    [Fact]
    public void NullItems_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(() =>
            Paginator.GetPage<int>(null!, 1, 10));
    }

    [Fact]
    public void InvalidPageNumber_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            Paginator.GetPage(
                new List<int> { 1, 2, 3 },
                0,
                2));
    }

    [Fact]
    public void InvalidPageSize_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            Paginator.GetPage(
                new List<int> { 1, 2, 3 },
                1,
                0));
    }
}