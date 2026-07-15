using Xunit;

public class JaggedArrayUtilsTests
{
    [Fact]
    public void FlattenAndFilterWords_ShouldFlattenTrimFilterAndSort()
    {
        var input = new[]
        {
            new[] { " Apple ", "Banana" },
            new string?[] { "Apple", null! },
            new[] { "  ", "Pear" }
        };

        var result = JaggedArrayUtils.FlattenAndFilterWords(input, 5);

        Assert.Equal(new[] { "Apple", "Banana" }, result);
    }

    [Fact]
    public void FlattenAndFilterWords_ShouldRemoveDuplicates()
    {
        var input = new[]
        {
            new[] { "Dog", "Dog " },
            new[] { "Cat", "Dog" }
        };

        var result = JaggedArrayUtils.FlattenAndFilterWords(input, 3);

        Assert.Equal(new[] { "Cat", "Dog" }, result);
    }

    [Fact]
    public void FlattenAndFilterWords_ShouldReturnEmpty_WhenNoWordsMatch()
    {
        var input = new[]
        {
            new[] { "A", "BB" }
        };

        var result = JaggedArrayUtils.FlattenAndFilterWords(input, 3);

        Assert.Empty(result);
    }

    [Fact]
    public void FlattenAndFilterWords_ShouldThrow_WhenWordsIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            JaggedArrayUtils.FlattenAndFilterWords(null!, 3));
    }

    [Fact]
    public void FlattenAndFilterWords_ShouldThrow_WhenMinimumLengthIsNotPositive()
    {
        var input = new[]
        {
            new[] { "Apple" }
        };

        Assert.Throws<ArgumentException>(() =>
            JaggedArrayUtils.FlattenAndFilterWords(input, 0));
    }
}