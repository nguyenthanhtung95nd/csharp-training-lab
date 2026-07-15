using Xunit;

public class ParallelMathTests
{
    [Fact]
    public void SquareAll_ShouldSquareNumbers()
    {
        var input = new List<int> { 1, 2, 3, 4 };

        var result = ParallelMath.SquareAll(input);

        Assert.Equal(new[] { 1, 4, 9, 16 }, result);
    }

    [Fact]
    public void SquareAll_ShouldPreserveOrder()
    {
        var input = new List<int> { 5, 1, 3 };

        var result = ParallelMath.SquareAll(input);

        Assert.Equal(new[] { 25, 1, 9 }, result);
    }

    [Fact]
    public void SquareAll_ShouldHandleNegativeNumbers()
    {
        var input = new List<int> { -2, -5 };

        var result = ParallelMath.SquareAll(input);

        Assert.Equal(new[] { 4, 25 }, result);
    }

    [Fact]
    public void SquareAll_ShouldReturnEmptyList()
    {
        var result = ParallelMath.SquareAll(new List<int>());

        Assert.Empty(result);
    }

    [Fact]
    public void SquareAll_ShouldThrow_WhenInputIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            ParallelMath.SquareAll(null!));
    }
}