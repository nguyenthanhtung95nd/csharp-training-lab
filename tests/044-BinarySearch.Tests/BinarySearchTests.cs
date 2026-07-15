using Xunit;

public class BinarySearchTests
{
    [Fact]
    public void Throws_When_Array_Is_Null()
    {
        Assert.Throws<ArgumentNullException>(() =>
            BinarySearchExercise.BinarySearch(null!, 1));
    }

    [Fact]
    public void Returns_Index_When_Target_Is_First_Element()
    {
        var numbers = new[] { 1, 3, 5, 7, 9 };

        var result =
            BinarySearchExercise.BinarySearch(numbers, 1);

        Assert.Equal(0, result);
    }

    [Fact]
    public void Returns_Index_When_Target_Is_Last_Element()
    {
        var numbers = new[] { 1, 3, 5, 7, 9 };

        var result =
            BinarySearchExercise.BinarySearch(numbers, 9);

        Assert.Equal(4, result);
    }

    [Fact]
    public void Returns_Index_When_Target_Is_Middle_Element()
    {
        var numbers = new[] { 1, 3, 5, 7, 9 };

        var result =
            BinarySearchExercise.BinarySearch(numbers, 5);

        Assert.Equal(2, result);
    }

    [Fact]
    public void Returns_Minus_One_When_Target_Not_Found()
    {
        var numbers = new[] { 1, 3, 5, 7, 9 };

        var result =
            BinarySearchExercise.BinarySearch(numbers, 4);

        Assert.Equal(-1, result);
    }

    [Fact]
    public void Returns_Minus_One_For_Empty_Array()
    {
        var numbers = Array.Empty<int>();

        var result =
            BinarySearchExercise.BinarySearch(numbers, 10);

        Assert.Equal(-1, result);
    }

    [Fact]
    public void Works_With_Single_Element_Array()
    {
        var numbers = new[] { 42 };

        Assert.Equal(
            0,
            BinarySearchExercise.BinarySearch(numbers, 42));

        Assert.Equal(
            -1,
            BinarySearchExercise.BinarySearch(numbers, 100));
    }
}