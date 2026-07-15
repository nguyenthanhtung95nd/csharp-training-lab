using Xunit;

public class TextTransformerTests
{
    [Fact]
    public void CapitalizeWords_ShouldCapitalizeEveryWord()
    {
        var result = TextTransformer.CapitalizeWords("hello world");

        Assert.Equal("Hello World", result);
    }

    [Fact]
    public void CapitalizeWords_ShouldConvertRemainingLettersToLowercase()
    {
        var result = TextTransformer.CapitalizeWords("hELLo WoRLD");

        Assert.Equal("Hello World", result);
    }

    [Fact]
    public void CapitalizeWords_ShouldPreserveMultipleSpaces()
    {
        var result = TextTransformer.CapitalizeWords("  hello   world  ");

        Assert.Equal("  Hello   World  ", result);
    }

    [Fact]
    public void CapitalizeWords_ShouldHandleSingleWord()
    {
        var result = TextTransformer.CapitalizeWords("CHATGPT");

        Assert.Equal("Chatgpt", result);
    }

    [Fact]
    public void CapitalizeWords_ShouldReturnEmptyString_WhenInputIsEmpty()
    {
        var result = TextTransformer.CapitalizeWords(string.Empty);

        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void CapitalizeWords_ShouldThrow_WhenSentenceIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            TextTransformer.CapitalizeWords(null!));
    }
}