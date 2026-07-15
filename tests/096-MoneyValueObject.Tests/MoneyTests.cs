using Xunit;

public class MoneyTests
{
    [Fact]
    public void Constructor_ShouldConvertCurrencyToUppercase()
    {
        var money = new Money(100m, "usd");

        Assert.Equal("USD", money.Currency);
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenCurrencyIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Money(10m, null!));
    }

    [Fact]
    public void EqualObjects_ShouldBeEqual()
    {
        var left = new Money(100m, "USD");
        var right = new Money(100m, "usd");

        Assert.Equal(left, right);
    }

    [Fact]
    public void Addition_ShouldReturnCombinedAmount()
    {
        var left = new Money(50m, "USD");
        var right = new Money(20m, "USD");

        var result = left + right;

        Assert.Equal(70m, result.Amount);
        Assert.Equal("USD", result.Currency);
    }

    [Fact]
    public void Addition_ShouldThrow_WhenCurrenciesDiffer()
    {
        var left = new Money(50m, "USD");
        var right = new Money(20m, "EUR");

        Assert.Throws<InvalidOperationException>(() =>
        {
            var _ = left + right;
        });
    }

    [Fact]
    public void Subtraction_ShouldReturnDifference()
    {
        var left = new Money(50m, "USD");
        var right = new Money(15m, "USD");

        var result = left - right;

        Assert.Equal(35m, result.Amount);
    }

    [Fact]
    public void Subtraction_ShouldThrow_WhenCurrenciesDiffer()
    {
        var left = new Money(50m, "USD");
        var right = new Money(15m, "JPY");

        Assert.Throws<InvalidOperationException>(() =>
        {
            var _ = left - right;
        });
    }

    [Fact]
    public void ToString_ShouldReturnFormattedMoney()
    {
        var money = new Money(123.4m, "usd");

        Assert.Equal("123.40 USD", money.ToString());
    }
}