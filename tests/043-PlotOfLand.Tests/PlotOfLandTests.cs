using Xunit;

public class PlotOfLandTests
{
    [Fact]
    public void Constructor_Throws_When_Area_Is_Negative()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PlotOfLand(-1, 100));
    }

    [Fact]
    public void Constructor_Throws_When_Price_Is_Negative()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PlotOfLand(1, -100));
    }

    [Fact]
    public void Calculates_TotalPrice()
    {
        var plot = new PlotOfLand(10, 1500m);

        Assert.Equal(
            15000m,
            plot.TotalPrice);
    }

    [Fact]
    public void Area_Is_Equal_Within_Margin()
    {
        var a = new PlotOfLand(10.00000, 100m);
        var b = new PlotOfLand(10.00005, 200m);

        Assert.True(
            a.IsAreaEqualTo(b));
    }

    [Fact]
    public void Area_Is_Not_Equal_When_Difference_Is_Too_Large()
    {
        var a = new PlotOfLand(10.0, 100m);
        var b = new PlotOfLand(10.01, 100m);

        Assert.False(
            a.IsAreaEqualTo(b));
    }

    [Fact]
    public void Area_Comparison_With_Null_Returns_False()
    {
        var plot = new PlotOfLand(10, 100m);

        Assert.False(
            plot.IsAreaEqualTo(null));
    }

    [Fact]
    public void Price_Is_Equal()
    {
        var a = new PlotOfLand(10, 500m);
        var b = new PlotOfLand(20, 500m);

        Assert.True(
            a.IsPriceEqualTo(b));
    }

    [Fact]
    public void Price_Is_Not_Equal()
    {
        var a = new PlotOfLand(10, 500m);
        var b = new PlotOfLand(10, 600m);

        Assert.False(
            a.IsPriceEqualTo(b));
    }

    [Fact]
    public void Price_Comparison_With_Null_Returns_False()
    {
        var plot = new PlotOfLand(10, 100m);

        Assert.False(
            plot.IsPriceEqualTo(null));
    }
}