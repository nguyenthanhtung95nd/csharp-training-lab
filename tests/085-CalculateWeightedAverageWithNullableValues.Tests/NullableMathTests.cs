using Xunit;

public class NullableMathTests
{
    [Fact]
    public void WeightedAverage_ShouldCalculateCorrectly()
    {
        var data = new List<(double?, double)>
        {
            (10, 2),
            (20, 3)
        };

        var result = NullableMath.WeightedAverage(data);

        Assert.Equal(16, result);
    }

    [Fact]
    public void WeightedAverage_ShouldIgnoreNullValues()
    {
        var data = new List<(double?, double)>
        {
            (10, 2),
            (null, 100),
            (20, 3)
        };

        var result = NullableMath.WeightedAverage(data);

        Assert.Equal(16, result);
    }

    [Fact]
    public void WeightedAverage_ShouldThrow_WhenAllValuesAreNull()
    {
        var data = new List<(double?, double)>
        {
            (null, 2),
            (null, 3)
        };

        var ex = Assert.Throws<ArgumentException>(() =>
            NullableMath.WeightedAverage(data));

        Assert.Equal("All values are null.", ex.Message);
    }

    [Fact]
    public void WeightedAverage_ShouldThrow_WhenTotalWeightIsZero()
    {
        var data = new List<(double?, double)>
        {
            (10, 0),
            (20, 0)
        };

        var ex = Assert.Throws<ArgumentException>(() =>
            NullableMath.WeightedAverage(data));

        Assert.Equal("Sum of weights must be greater than zero.", ex.Message);
    }

    [Fact]
    public void WeightedAverage_ShouldThrow_WhenDataIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            NullableMath.WeightedAverage(null!));
    }
}