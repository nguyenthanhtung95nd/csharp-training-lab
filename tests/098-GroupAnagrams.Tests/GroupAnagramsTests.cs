using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

public class GroupAnagramsTests
{
    [Fact]
    public void ShouldThrow_WhenWordsIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            AnagramGrouper.GroupAnagrams(null!));
    }

    [Fact]
    public void ShouldReturnEmptyList_WhenInputIsEmpty()
    {
        var result = AnagramGrouper.GroupAnagrams(new List<string>());

        Assert.Empty(result);
    }

    [Fact]
    public void ShouldGroupSimpleAnagrams()
    {
        var words = new List<string>
        {
            "eat", "tea", "tan", "ate", "nat", "bat"
        };

        var result = AnagramGrouper.GroupAnagrams(words);

        Assert.Equal(3, result.Count);

        Assert.Contains(result, g => g.OrderBy(x => x)
            .SequenceEqual(new[] { "ate", "eat", "tea" }));

        Assert.Contains(result, g => g.OrderBy(x => x)
            .SequenceEqual(new[] { "nat", "tan" }));

        Assert.Contains(result, g => g.SequenceEqual(new[] { "bat" }));
    }

    [Fact]
    public void ShouldKeepDuplicatesInSameGroup()
    {
        var words = new List<string>
        {
            "abc",
            "cab",
            "abc"
        };

        var result = AnagramGrouper.GroupAnagrams(words);

        Assert.Single(result);

        Assert.Equal(3, result[0].Count);
    }

    [Fact]
    public void ShouldReturnSingleGroup_WhenAllWordsAreAnagrams()
    {
        var words = new List<string>
        {
            "abc",
            "cab",
            "bca",
            "acb"
        };

        var result = AnagramGrouper.GroupAnagrams(words);

        Assert.Single(result);
        Assert.Equal(4, result[0].Count);
    }

    [Fact]
    public void ShouldReturnSeparateGroups_WhenNoWordsMatch()
    {
        var words = new List<string>
        {
            "cat",
            "dog",
            "fish"
        };

        var result = AnagramGrouper.GroupAnagrams(words);

        Assert.Equal(3, result.Count);
        Assert.All(result, group => Assert.Single(group));
    }
}