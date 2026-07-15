using Xunit;

public class ArrayLinqPracticeTests
{
    [Fact]
    public void FormatDiagonalWords_ShouldReturnFormattedDiagonalWords()
    {
        var input = new[,]
        {
            { "CAT", "DOG" },
            { "FOX", "BIRD" }
        };

        var result = ArrayLinqPractice.FormatDiagonalWords(input);

        Assert.Equal(new[] { "Cat", "Bird" }, result);
    }

    [Fact]
    public void FormatDiagonalWords_ShouldHandleThreeByThreeMatrix()
    {
        var input = new[,]
        {
            { "HELLO", "A", "B" },
            { "C", "WORLD", "D" },
            { "E", "F", "CHATGPT" }
        };

        var result = ArrayLinqPractice.FormatDiagonalWords(input);

        Assert.Equal(new[] { "Hello", "World", "Chatgpt" }, result);
    }

    [Fact]
    public void FormatDiagonalWords_ShouldHandleSingleElementMatrix()
    {
        var input = new[,]
        {
            { "TEST" }
        };

        var result = ArrayLinqPractice.FormatDiagonalWords(input);

        Assert.Equal(new[] { "Test" }, result);
    }

    [Fact]
    public void FormatDiagonalWords_ShouldHandleAlreadyFormattedWords()
    {
        var input = new[,]
        {
            { "Cat", "DOG" },
            { "FOX", "Bird" }
        };

        var result = ArrayLinqPractice.FormatDiagonalWords(input);

        Assert.Equal(new[] { "Cat", "Bird" }, result);
    }

    [Fact]
    public void FormatDiagonalWords_ShouldThrow_WhenInputIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            ArrayLinqPractice.FormatDiagonalWords(null!));
    }
}