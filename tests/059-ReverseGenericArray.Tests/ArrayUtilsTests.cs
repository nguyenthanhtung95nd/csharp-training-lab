using FluentAssertions;

namespace ReverseGenericArray.Tests;

public class ArrayUtilsTests
{
    [Fact]
    public void ReverseArray_ShouldReverseIntegerArray()
    {
        var input = new[] { 1, 2, 3, 4 };

        var result = ArrayUtils.ReverseArray(input);

        result.Should().Equal(4, 3, 2, 1);
    }

    [Fact]
    public void ReverseArray_ShouldReverseStringArray()
    {
        var input = new[] { "A", "B", "C" };

        var result = ArrayUtils.ReverseArray(input);

        result.Should().Equal("C", "B", "A");
    }

    [Fact]
    public void ReverseArray_ShouldReturnNewArray()
    {
        var input = new[] { 1, 2, 3 };

        var result = ArrayUtils.ReverseArray(input);

        ReferenceEquals(input, result).Should().BeFalse();
    }

    [Fact]
    public void ReverseArray_ShouldNotModifyOriginalArray()
    {
        var input = new[] { 1, 2, 3 };

        _ = ArrayUtils.ReverseArray(input);

        input.Should().Equal(1, 2, 3);
    }

    [Fact]
    public void ReverseArray_ShouldHandleSingleElement()
    {
        var input = new[] { 10 };

        var result = ArrayUtils.ReverseArray(input);

        result.Should().Equal(10);
    }

    [Fact]
    public void ReverseArray_ShouldHandleEmptyArray()
    {
        var input = Array.Empty<int>();

        var result = ArrayUtils.ReverseArray(input);

        result.Should().BeEmpty();
    }
}