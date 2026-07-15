using Xunit;

public class ReverseStringTests
{
    [Fact]
    public void Throws_When_Input_Is_Null()
    {
        Assert.Throws<ArgumentNullException>(() =>
            ReverseString.Reverse(null!));
    }

    [Fact]
    public void Returns_Empty_String()
    {
        var result =
            ReverseString.Reverse("");

        Assert.Equal("", result);
    }

    [Fact]
    public void Reverses_Normal_String()
    {
        var result =
            ReverseString.Reverse("hello");

        Assert.Equal("olleh", result);
    }

    [Fact]
    public void Reverses_Single_Character()
    {
        var result =
            ReverseString.Reverse("A");

        Assert.Equal("A", result);
    }

    [Fact]
    public void Reverses_String_With_Spaces()
    {
        var result =
            ReverseString.Reverse("abc def");

        Assert.Equal("fed cba", result);
    }
}