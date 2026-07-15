using Xunit;

public class SumInRangeTests
{
    [Fact]
    public void Returns_Sum_Within_Range()
    {
        var result = SumInRange.Execute(
            1,
            4,
            5, 10, 15, 20, 25, 30);

        Assert.Equal(45, result);
    }

    [Fact]
    public void Clamps_Start_When_Negative()
    {
        var result = SumInRange.Execute(
            -5,
            2,
            5, 10, 15);

        Assert.Equal(15, result);
    }

    [Fact]
    public void Clamps_End_When_Too_Large()
    {
        var result = SumInRange.Execute(
            2,
            100,
            5, 10, 15, 20);

        Assert.Equal(35, result);
    }

    [Fact]
    public void Returns_Zero_When_Start_Equals_End()
    {
        var result = SumInRange.Execute(
            2,
            2,
            5, 10, 15);

        Assert.Equal(0, result);
    }

    [Fact]
    public void Returns_Zero_When_Start_Is_Greater_Than_End()
    {
        var result = SumInRange.Execute(
            4,
            2,
            5, 10, 15, 20);

        Assert.Equal(0, result);
    }

    [Fact]
    public void Returns_Zero_For_Empty_Array()
    {
        var result = SumInRange.Execute(
            0,
            5);

        Assert.Equal(0, result);
    }
}