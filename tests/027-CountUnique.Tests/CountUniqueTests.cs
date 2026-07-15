using Xunit;

public class CountUniqueTests
{
    [Fact]
    public void Counts_Unique_Integers()
    {
        var numbers = new List<int>
        {
            1,2,2,3,1,4
        };

        var result =
            CountUnique.CountUniqueItems(numbers);

        Assert.Equal(4, result);
    }

    [Fact]
    public void Counts_Unique_Strings()
    {
        var words = new List<string>
        {
            "cat",
            "dog",
            "cat",
            "bird"
        };

        var result =
            CountUnique.CountUniqueItems(words);

        Assert.Equal(3, result);
    }

    [Fact]
    public void Empty_List_Returns_Zero()
    {
        var result =
            CountUnique.CountUniqueItems(new List<int>());

        Assert.Equal(0, result);
    }

    [Fact]
    public void All_Duplicates_Return_One()
    {
        var result =
            CountUnique.CountUniqueItems(
                new List<int>
                {
                    5,5,5,5
                });

        Assert.Equal(1, result);
    }

    [Fact]
    public void All_Unique_Returns_Count()
    {
        var result =
            CountUnique.CountUniqueItems(
                new List<int>
                {
                    1,2,3,4,5
                });

        Assert.Equal(5, result);
    }
}