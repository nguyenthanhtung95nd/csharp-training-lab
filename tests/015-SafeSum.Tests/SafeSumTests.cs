using Xunit;

public class SafeSumTests
{
    [Fact]
    public void Returns_Sum_For_Normal_Numbers()
    {
        var result = SafeSum.Execute(new[] { 1, 2, 3 });

        Assert.Equal(6L, result);
    }

    [Fact]
    public void Returns_Zero_For_Empty_Collection()
    {
        var result = SafeSum.Execute(Array.Empty<int>());

        Assert.Equal(0L, result);
    }

    [Fact]
    public void Supports_Negative_Numbers()
    {
        var result = SafeSum.Execute(new[] { -5, 10, -2 });

        Assert.Equal(3L, result);
    }

    [Fact]
    public void Can_Exceed_Int_MaxValue()
    {
        var result = SafeSum.Execute(new[]
        {
            int.MaxValue,
            1
        });

        Assert.Equal((long)int.MaxValue + 1, result);
    }

    [Fact]
    public void Can_Sum_Multiple_Large_Values()
    {
        var result = SafeSum.Execute(new[]
        {
            int.MaxValue,
            int.MaxValue,
            int.MaxValue
        });

        Assert.Equal((long)int.MaxValue * 3, result);
    }
}