using Xunit;

public class CalculateDiscountedPriceTests
{
    [Fact]
    public void Throws_When_BasePrice_Is_Negative()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CalculateDiscountedPrice.Calculate(-1, GoodsType.Basic));
    }

    [Fact]
    public void Throws_When_Discount_Is_Negative()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CalculateDiscountedPrice.Calculate(100, GoodsType.Basic, -1));
    }

    [Fact]
    public void Throws_When_Discount_Greater_Than_100()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CalculateDiscountedPrice.Calculate(100, GoodsType.Basic, 101));
    }

    [Fact]
    public void Calculates_Basic_Goods()
    {
        var result =
            CalculateDiscountedPrice.Calculate(
                100,
                GoodsType.Basic,
                10);

        Assert.Equal(96.3m, result);
    }

    [Fact]
    public void Calculates_Luxury_Goods()
    {
        var result =
            CalculateDiscountedPrice.Calculate(
                100,
                GoodsType.Luxury,
                10);

        Assert.Equal(104.4m, result);
    }
}