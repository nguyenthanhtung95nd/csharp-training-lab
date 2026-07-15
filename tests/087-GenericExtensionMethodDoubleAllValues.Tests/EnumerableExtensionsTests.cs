using Xunit;

public class EnumerableExtensionsTests
{
    [Fact]
    public void DoubleAll_ShouldDuplicateIntegers()
    {
        var numbers = new[] { 1, 2, 3 };

        var result = numbers.DoubleAll();

        Assert.Equal(new[] { 1, 1, 2, 2, 3, 3 }, result);
    }

    [Fact]
    public void DoubleAll_ShouldDuplicateStrings()
    {
        var values = new[] { "A", "B" };

        var result = values.DoubleAll();

        Assert.Equal(new[] { "A", "A", "B", "B" }, result);
    }

    [Fact]
    public void DoubleAll_ShouldReturnEmpty_WhenSourceIsEmpty()
    {
        var values = Array.Empty<int>();

        var result = values.DoubleAll();

        Assert.Empty(result);
    }

    [Fact]
    public void DoubleAll_ShouldPreserveOrder()
    {
        var values = new[] { 5, 1, 9 };

        var result = values.DoubleAll();

        Assert.Equal(new[] { 5, 5, 1, 1, 9, 9 }, result);
    }

    [Fact]
    public void DoubleAll_ShouldThrow_WhenSourceIsNull()
    {
        IEnumerable<int> values = null!;

        Assert.Throws<ArgumentNullException>(() => values.DoubleAll().ToList());
    }
}