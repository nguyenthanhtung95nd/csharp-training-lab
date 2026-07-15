using Xunit;

public class ContainsNegativeTests
{
    [Fact]
    public void Returns_True_When_A_Negative_Number_Exists()
    {
        var numbers = new[] { 5, 3, 0, -1, 7 };

        var result = ContainsNegative.Execute(numbers);

        Assert.True(result);
    }

    [Fact]
    public void Returns_False_When_All_Numbers_Are_Positive()
    {
        var numbers = new[] { 1, 2, 3, 4 };

        var result = ContainsNegative.Execute(numbers);

        Assert.False(result);
    }

    [Fact]
    public void Returns_False_For_Empty_Collection()
    {
        var numbers = Array.Empty<int>();

        var result = ContainsNegative.Execute(numbers);

        Assert.False(result);
    }
}