using Xunit;

public class HouseRecordTests
{
    [Fact]
    public void Stores_All_Properties()
    {
        var house = new House(
            "123 Main St",
            120.5m,
            3,
            true);

        Assert.Equal("123 Main St", house.Address);
        Assert.Equal(120.5m, house.FloorArea);
        Assert.Equal(3, house.BedroomCount);
        Assert.True(house.HasGarage);
    }

    [Fact]
    public void Two_Equal_Records_Should_Be_Equal()
    {
        var h1 = new House("A", 100m, 2, true);
        var h2 = new House("A", 100m, 2, true);

        Assert.Equal(h1, h2);
    }

    [Fact]
    public void Different_Records_Should_Not_Be_Equal()
    {
        var h1 = new House("A", 100m, 2, true);
        var h2 = new House("B", 100m, 2, true);

        Assert.NotEqual(h1, h2);
    }

    [Fact]
    public void Supports_Deconstruction()
    {
        var house = new House(
            "ABC",
            150m,
            4,
            false);

        var (address, area, bedrooms, garage) = house;

        Assert.Equal("ABC", address);
        Assert.Equal(150m, area);
        Assert.Equal(4, bedrooms);
        Assert.False(garage);
    }

    [Fact]
    public void ToString_Should_Contain_Property_Values()
    {
        var house = new House(
            "ABC",
            150m,
            4,
            true);

        var text = house.ToString();

        Assert.Contains("ABC", text);
        Assert.Contains("150", text);
        Assert.Contains("4", text);
    }
}