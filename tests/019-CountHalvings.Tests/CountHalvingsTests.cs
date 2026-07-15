using Xunit;

public class CountHalvingsTests
{
    [Theory]
    [InlineData(8, 4)]
    [InlineData(16, 5)]
    [InlineData(1, 1)]
    [InlineData(0.5, 1)]
    [InlineData(3, 2)]
    public void Counts_Halvings_Correctly(
        double value,
        int expected)
    {
        var result = CountHalvings.Execute(value);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Zero_Should_Return_One()
    {
        Assert.Equal(1, CountHalvings.Execute(0));
    }

    [Fact]
    public void Throws_For_Negative_Number()
    {
        Assert.Throws<ArgumentException>(() =>
            CountHalvings.Execute(-1));
    }
}