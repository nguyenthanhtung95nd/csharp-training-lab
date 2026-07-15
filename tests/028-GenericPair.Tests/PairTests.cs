using Xunit;

public class PairTests
{
    [Fact]
    public void Constructor_Sets_Values()
    {
        var pair = new Pair<int>(1, 2);

        Assert.Equal(1, pair.First);
        Assert.Equal(2, pair.Second);
    }

    [Fact]
    public void Swap_Integer_Values()
    {
        var pair = new Pair<int>(10, 20);

        pair.Swap();

        Assert.Equal(20, pair.First);
        Assert.Equal(10, pair.Second);
    }

    [Fact]
    public void Swap_String_Values()
    {
        var pair = new Pair<string>("Hello", "World");

        pair.Swap();

        Assert.Equal("World", pair.First);
        Assert.Equal("Hello", pair.Second);
    }

    [Fact]
    public void Swap_Boolean_Values()
    {
        var pair = new Pair<bool>(true, false);

        pair.Swap();

        Assert.False(pair.First);
        Assert.True(pair.Second);
    }

    [Fact]
    public void Swap_Same_Value()
    {
        var pair = new Pair<int>(5, 5);

        pair.Swap();

        Assert.Equal(5, pair.First);
        Assert.Equal(5, pair.Second);
    }
}