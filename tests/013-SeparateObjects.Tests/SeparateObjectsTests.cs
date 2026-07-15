using Xunit;

public class SeparateObjectsTests
{
    [Fact]
    public void Separates_Integers_Strings_And_Unknowns()
    {
        var input = new object[]
        {
            1,
            "hello",
            true,
            5,
            "world",
            3.14
        };

        var result = SeparateObjects.Execute(input);

        Assert.Equal(new[] { 1, 5 }, result.Integers);
        Assert.Equal(new[] { "hello", "world" }, result.Strings);
        Assert.Equal(2, result.UnknownCount);
    }

    [Fact]
    public void Returns_Empty_Collections_When_Input_Is_Empty()
    {
        var result = SeparateObjects.Execute(Array.Empty<object>());

        Assert.Empty(result.Integers);
        Assert.Empty(result.Strings);
        Assert.Equal(0, result.UnknownCount);
    }

    [Fact]
    public void Handles_Only_Integers()
    {
        var result = SeparateObjects.Execute(new object[]
        {
            10,
            20,
            30
        });

        Assert.Equal(new[] { 10, 20, 30 }, result.Integers);
        Assert.Empty(result.Strings);
        Assert.Equal(0, result.UnknownCount);
    }

    [Fact]
    public void Handles_Only_Strings()
    {
        var result = SeparateObjects.Execute(new object[]
        {
            "A",
            "B",
            "C"
        });

        Assert.Empty(result.Integers);
        Assert.Equal(new[] { "A", "B", "C" }, result.Strings);
        Assert.Equal(0, result.UnknownCount);
    }

    [Fact]
    public void Counts_Unknown_Objects()
    {
        var result = SeparateObjects.Execute(new object[]
        {
            DateTime.Now,
            new object(),
            false
        });

        Assert.Empty(result.Integers);
        Assert.Empty(result.Strings);
        Assert.Equal(3, result.UnknownCount);
    }
}