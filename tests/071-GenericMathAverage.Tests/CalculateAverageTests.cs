using FluentAssertions;

namespace _071_GenericMathAverage.Tests;

public class CalculateAverageTests
{
    [Fact]
    public void Should_Calculate_Int_Average()
    {
        var result = MathUtils.CalculateAverage(new[] { 1, 2, 3 });

        result.Should().Be(2);
    }

    [Fact]
    public void Should_Calculate_Double_Average()
    {
        var result = MathUtils.CalculateAverage(new[] { 1.5, 2.5 });

        result.Should().Be(2.0);
    }

    [Fact]
    public void Should_Calculate_Decimal_Average()
    {
        var result = MathUtils.CalculateAverage(
            new[] { 10m, 20m, 30m });

        result.Should().Be(20m);
    }

    [Fact]
    public void Should_Return_Same_Value_For_Single_Element()
    {
        var result = MathUtils.CalculateAverage(new[] { 99 });

        result.Should().Be(99);
    }

    [Fact]
    public void Should_Throw_When_Array_Is_Empty()
    {
        FluentActions
            .Invoking(() => MathUtils.CalculateAverage(Array.Empty<int>()))
            .Should()
            .Throw<ArgumentException>()
            .WithMessage("Array cannot be empty.");
    }

    [Fact]
    public void Should_Throw_When_Array_Is_Null()
    {
        FluentActions
            .Invoking(() => MathUtils.CalculateAverage<int>(null!))
            .Should()
            .Throw<ArgumentNullException>();
    }
}