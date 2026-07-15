using Xunit;

public class CalculateShippingCostTests
{
    [Fact]
    public void Returns_10_For_Non_Premium_Order_Under_50()
    {
        var result = CalculateShippingCost.Execute(40m, false);

        Assert.Equal(10m, result);
    }

    [Fact]
    public void Returns_5_For_Premium_Order_Under_50()
    {
        var result = CalculateShippingCost.Execute(40m, true);

        Assert.Equal(5m, result);
    }

    [Fact]
    public void Returns_5_For_Non_Premium_Order_50_Or_More()
    {
        var result = CalculateShippingCost.Execute(50m, false);

        Assert.Equal(5m, result);
    }

    [Fact]
    public void Returns_0_For_Premium_Order_50_Or_More()
    {
        var result = CalculateShippingCost.Execute(50m, true);

        Assert.Equal(0m, result);
    }

    [Theory]
    [InlineData(49.99, false, 10)]
    [InlineData(49.99, true, 5)]
    [InlineData(50, false, 5)]
    [InlineData(100, true, 0)]
    public void Returns_Expected_Shipping_Cost(
        decimal orderTotal,
        bool isPremiumMember,
        decimal expected)
    {
        var result = CalculateShippingCost.Execute(orderTotal, isPremiumMember);

        Assert.Equal(expected, result);
    }
}