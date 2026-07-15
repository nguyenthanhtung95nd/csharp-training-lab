using Xunit;

public class FactorialRecursionTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(3, 6)]
    [InlineData(5, 120)]
    [InlineData(6, 720)]
    public void Calculates_Factorial(
        int number,
        int expected)
    {
        var result =
            FactorialRecursion.CalculateFactorial(number);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Throws_When_Number_Is_Negative()
    {
        Assert.Throws<ArgumentException>(() =>
        {
            FactorialRecursion.CalculateFactorial(-1);
        });
    }
}