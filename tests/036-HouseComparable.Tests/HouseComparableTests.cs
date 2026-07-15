using Xunit;

public class HouseComparableTests
{
    [Fact]
    public void Smaller_House_Should_Return_Negative()
    {
        var small = new House("A", 80);
        var large = new House("B", 120);

        Assert.True(small.CompareTo(large) < 0);
    }

    [Fact]
    public void Larger_House_Should_Return_Positive()
    {
        var small = new House("A", 80);
        var large = new House("B", 120);

        Assert.True(large.CompareTo(small) > 0);
    }

    [Fact]
    public void Same_Area_Should_Return_Zero()
    {
        var h1 = new House("A", 100);
        var h2 = new House("B", 100);

        Assert.Equal(0, h1.CompareTo(h2));
    }

    [Fact]
    public void Compare_To_Null_Should_Return_Positive()
    {
        var house = new House("A", 100);

        Assert.True(house.CompareTo(null) > 0);
    }

    [Fact]
    public void List_Should_Be_Sorted_By_FloorArea()
    {
        var houses = new List<House>
        {
            new House("Large", 250),
            new House("Small", 80),
            new House("Medium", 150)
        };

        houses.Sort();

        Assert.Equal("Small", houses[0].Address);
        Assert.Equal("Medium", houses[1].Address);
        Assert.Equal("Large", houses[2].Address);
    }
}