using Xunit;

public class ArraySorterTests
{
    [Fact]
    public void Throws_When_Array_Is_Null()
    {
        Assert.Throws<ArgumentNullException>(
            () => ArraySorter.Sort(null!));
    }

    [Fact]
    public void Sorts_Array_In_Ascending_Order()
    {
        var numbers = new[] { 5, 2, 8, 1, 9 };

        ArraySorter.Sort(numbers);

        Assert.Equal(
            new[] { 1, 2, 5, 8, 9 },
            numbers);
    }

    [Fact]
    public void Sorts_Array_With_Duplicate_Values()
    {
        var numbers = new[] { 4, 2, 4, 1, 2 };

        ArraySorter.Sort(numbers);

        Assert.Equal(
            new[] { 1, 2, 2, 4, 4 },
            numbers);
    }

    [Fact]
    public void Sorts_Array_With_One_Element()
    {
        var numbers = new[] { 10 };

        ArraySorter.Sort(numbers);

        Assert.Equal(
            new[] { 10 },
            numbers);
    }

    [Fact]
    public void Sorts_Empty_Array()
    {
        var numbers = Array.Empty<int>();

        ArraySorter.Sort(numbers);

        Assert.Empty(numbers);
    }

    [Fact]
    public void Sorts_Already_Sorted_Array()
    {
        var numbers = new[] { 1, 2, 3, 4, 5 };

        ArraySorter.Sort(numbers);

        Assert.Equal(
            new[] { 1, 2, 3, 4, 5 },
            numbers);
    }

    [Fact]
    public void Sorts_Array_In_Reverse_Order()
    {
        var numbers = new[] { 5, 4, 3, 2, 1 };

        ArraySorter.Sort(numbers);

        Assert.Equal(
            new[] { 1, 2, 3, 4, 5 },
            numbers);
    }
}