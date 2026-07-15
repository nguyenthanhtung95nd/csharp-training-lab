using System;
using System.Collections.Generic;
using Xunit;

public class StringFilterTests
{
    [Fact]
    public void RemoveNulls_ShouldRemoveAllNullValues()
    {
        var input = new List<string?>
        {
            "A",
            null,
            "B",
            null,
            "C"
        };

        var result = StringFilter.RemoveNulls(input);

        Assert.Equal(new[] { "A", "B", "C" }, result);
    }

    [Fact]
    public void RemoveNulls_NoNulls_ShouldReturnSameValues()
    {
        var input = new List<string?>
        {
            "One",
            "Two",
            "Three"
        };

        var result = StringFilter.RemoveNulls(input);

        Assert.Equal(new[] { "One", "Two", "Three" }, result);
    }

    [Fact]
    public void RemoveNulls_AllNulls_ShouldReturnEmptyList()
    {
        var input = new List<string?>
        {
            null,
            null,
            null
        };

        var result = StringFilter.RemoveNulls(input);

        Assert.Empty(result);
    }

    [Fact]
    public void RemoveNulls_EmptyList_ShouldReturnEmptyList()
    {
        var result = StringFilter.RemoveNulls(new List<string?>());

        Assert.Empty(result);
    }

    [Fact]
    public void RemoveNulls_ShouldPreserveOrder()
    {
        var input = new List<string?>
        {
            "First",
            null,
            "Second",
            "Third",
            null,
            "Fourth"
        };

        var result = StringFilter.RemoveNulls(input);

        Assert.Equal(
            new[]
            {
                "First",
                "Second",
                "Third",
                "Fourth"
            },
            result);
    }

    [Fact]
    public void RemoveNulls_ShouldNotModifyOriginalList()
    {
        var input = new List<string?>
        {
            "A",
            null,
            "B"
        };

        StringFilter.RemoveNulls(input);

        Assert.Equal(3, input.Count);
        Assert.Null(input[1]);
    }

    [Fact]
    public void RemoveNulls_NullInput_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(() =>
            StringFilter.RemoveNulls(null!));
    }
}