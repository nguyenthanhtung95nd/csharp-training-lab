using Xunit;

namespace SpanSlice.Tests;

public class SpanHelperTests
{
    [Fact]
    public void Should_Throw_When_Input_Is_Null()
    {
        Assert.Throws<ArgumentNullException>(
            () => SpanHelper.GetSlice(null!, 0, 1));
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(0, -1)]
    [InlineData(5, 2)]
    [InlineData(2, 10)]
    public void Should_Throw_When_Range_Is_Invalid(
        int start,
        int length)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => SpanHelper.GetSlice("Hello", start, length));
    }

    [Fact]
    public void Should_Return_First_Word()
    {
        string result = SpanHelper.GetSlice("Hello World", 0, 5);

        Assert.Equal("Hello", result);
    }

    [Fact]
    public void Should_Return_Last_Word()
    {
        string result = SpanHelper.GetSlice("Hello World", 6, 5);

        Assert.Equal("World", result);
    }

    [Fact]
    public void Should_Return_Middle_Slice()
    {
        string result = SpanHelper.GetSlice("abcdef", 2, 3);

        Assert.Equal("cde", result);
    }

    [Fact]
    public void Should_Return_Empty_String()
    {
        string result = SpanHelper.GetSlice("abcdef", 3, 0);

        Assert.Equal(string.Empty, result);
    }
}