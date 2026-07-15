using Xunit;

public class FibonacciIteratorTests
{
    [Fact]
    public void Returns_Empty_When_Cap_Is_Negative()
    {
        var result =
            FibonacciIterator.GetFibonacciSequence(-1);

        Assert.Empty(result);
    }

    [Fact]
    public void Returns_Only_Zero()
    {
        var result =
            FibonacciIterator.GetFibonacciSequence(0);

        Assert.Equal(
            new[] { 0 },
            result);
    }

    [Fact]
    public void Returns_First_Two_Numbers()
    {
        var result =
            FibonacciIterator.GetFibonacciSequence(1);

        Assert.Equal(
            new[] { 0, 1, 1 },
            result);
    }

    [Fact]
    public void Returns_Correct_Sequence()
    {
        var result =
            FibonacciIterator.GetFibonacciSequence(10);

        Assert.Equal(
            new[] { 0, 1, 1, 2, 3, 5, 8 },
            result);
    }

    [Fact]
    public void Stops_When_Value_Exceeds_Cap()
    {
        var result =
            FibonacciIterator.GetFibonacciSequence(20);

        Assert.Equal(
            new[] { 0, 1, 1, 2, 3, 5, 8, 13 },
            result);
    }
}