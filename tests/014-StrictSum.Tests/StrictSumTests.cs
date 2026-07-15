using Xunit;

public class StrictSumTests
{
    [Fact]
    public void Returns_Sum_For_Normal_Numbers()
    {
        var result = StrictSum.Execute(new[] { 1, 2, 3, 4 });

        Assert.Equal(10, result);
    }

    [Fact]
    public void Returns_Zero_For_Empty_Collection()
    {
        var result = StrictSum.Execute(Array.Empty<int>());

        Assert.Equal(0, result);
    }

    [Fact]
    public void Supports_Negative_Numbers()
    {
        var result = StrictSum.Execute(new[] { -5, 10, -2 });

        Assert.Equal(3, result);
    }

    [Fact]
    public void Throws_When_Positive_Overflow_Occurs()
    {
        Assert.Throws<OverflowException>(() =>
            StrictSum.Execute(new[]
            {
                int.MaxValue,
                1
            }));
    }

    [Fact]
    public void Throws_When_Negative_Overflow_Occurs()
    {
        Assert.Throws<OverflowException>(() =>
            StrictSum.Execute(new[]
            {
                int.MinValue,
                -1
            }));
    }
}