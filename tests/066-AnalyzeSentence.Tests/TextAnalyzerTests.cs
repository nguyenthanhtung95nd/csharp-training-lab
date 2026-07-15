using Xunit;

namespace AnalyzeSentence.Tests;

public class TextAnalyzerTests
{
    [Fact]
    public void Should_Throw_When_Sentence_Is_Null()
    {
        Assert.Throws<ArgumentNullException>(
            () => TextAnalyzer.AnalyzeSentence(null!));
    }

    [Fact]
    public void Should_Return_Zero_For_Empty_String()
    {
        var result = TextAnalyzer.AnalyzeSentence("");

        Assert.Equal(0, result.WordCount);
        Assert.Equal("", result.LongestWord);
    }

    [Fact]
    public void Should_Return_Zero_For_Whitespace()
    {
        var result = TextAnalyzer.AnalyzeSentence("   \t\r\n ");

        Assert.Equal(0, result.WordCount);
        Assert.Equal("", result.LongestWord);
    }

    [Fact]
    public void Should_Count_Words()
    {
        var result = TextAnalyzer.AnalyzeSentence("The quick brown fox");

        Assert.Equal(4, result.WordCount);
    }

    [Fact]
    public void Should_Return_Longest_Word()
    {
        var result = TextAnalyzer.AnalyzeSentence("The quick brown fox");

        Assert.Equal("quick", result.LongestWord);
    }

    [Fact]
    public void Should_Return_First_Longest_When_Tied()
    {
        var result = TextAnalyzer.AnalyzeSentence("one two six");

        Assert.Equal("one", result.LongestWord);
    }

    [Fact]
    public void Should_Handle_Multiple_Separators()
    {
        var result = TextAnalyzer.AnalyzeSentence("one\tthree\r\nfour");

        Assert.Equal(3, result.WordCount);
        Assert.Equal("three", result.LongestWord);
    }
}