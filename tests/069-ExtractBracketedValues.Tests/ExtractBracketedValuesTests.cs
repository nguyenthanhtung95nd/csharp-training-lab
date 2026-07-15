using FluentAssertions;

namespace _069_ExtractBracketedValues.Tests;

public class ExtractBracketedValuesTests
{
    [Fact]
    public void Should_Extract_Multiple_Values()
    {
        var result = BracketExtractor.ExtractBracketedValues("[John][Alice][Bob]");

        result.Should().Equal("John", "Alice", "Bob");
    }

    [Fact]
    public void Should_Extract_Value_Inside_Text()
    {
        var result = BracketExtractor.ExtractBracketedValues("Hello [World]!");

        result.Should().Equal("World");
    }

    [Fact]
    public void Should_Return_Empty_When_No_Brackets()
    {
        var result = BracketExtractor.ExtractBracketedValues("Hello World");

        result.Should().BeEmpty();
    }

    [Fact]
    public void Should_Ignore_Incomplete_Brackets()
    {
        var result = BracketExtractor.ExtractBracketedValues("[Hello");

        result.Should().BeEmpty();
    }

    [Fact]
    public void Should_Extract_Empty_Value()
    {
        var result = BracketExtractor.ExtractBracketedValues("[]");

        result.Should().ContainSingle()
            .Which.Should().BeEmpty();
    }

    [Fact]
    public void Should_Throw_When_Input_Is_Null()
    {
        FluentActions
            .Invoking(() => BracketExtractor.ExtractBracketedValues(null!))
            .Should()
            .Throw<ArgumentNullException>();
    }
}