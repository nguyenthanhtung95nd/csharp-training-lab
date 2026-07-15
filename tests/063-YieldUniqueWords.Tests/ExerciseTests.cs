using Xunit;

public class ExerciseTests
{
    [Fact]
    public void Should_Yield_All_Unique_Words()
    {
        var words = new List<string>
        {
            "apple",
            "banana",
            "orange"
        };

        var result = Exercise.GetUniqueWords(words).ToList();

        Assert.Equal(
            new[] { "apple", "banana", "orange" },
            result);
    }

    [Fact]
    public void Should_Stop_When_First_Duplicate_Is_Found()
    {
        var words = new List<string>
        {
            "apple",
            "banana",
            "apple",
            "orange"
        };

        var result = Exercise.GetUniqueWords(words).ToList();

        Assert.Equal(
            new[] { "apple", "banana" },
            result);
    }

    [Fact]
    public void Should_Stop_When_First_Item_Is_Duplicate()
    {
        var words = new List<string>
        {
            "apple",
            "apple",
            "banana"
        };

        var result = Exercise.GetUniqueWords(words).ToList();

        Assert.Equal(
            new[] { "apple" },
            result);
    }

    [Fact]
    public void Should_Return_Empty_When_Input_Is_Empty()
    {
        var result = Exercise.GetUniqueWords(new List<string>()).ToList();

        Assert.Empty(result);
    }

    [Fact]
    public void Should_Throw_When_Input_Is_Null()
    {
        Assert.Throws<ArgumentNullException>(() =>
            Exercise.GetUniqueWords(null).ToList());
    }
}