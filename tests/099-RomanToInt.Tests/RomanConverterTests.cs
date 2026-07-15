using Xunit;

public class RomanConverterTests
{
    [Theory]
    [InlineData("I", 1)]
    [InlineData("III", 3)]
    [InlineData("V", 5)]
    [InlineData("X", 10)]
    [InlineData("L", 50)]
    [InlineData("C", 100)]
    [InlineData("D", 500)]
    [InlineData("M", 1000)]
    public void SingleSymbol_ShouldReturnExpectedValue(
        string roman,
        int expected)
    {
        Assert.Equal(expected, RomanConverter.RomanToInt(roman));
    }

    [Theory]
    [InlineData("IV", 4)]
    [InlineData("IX", 9)]
    [InlineData("XL", 40)]
    [InlineData("XC", 90)]
    [InlineData("CD", 400)]
    [InlineData("CM", 900)]
    public void SubtractiveNotation_ShouldReturnExpectedValue(
        string roman,
        int expected)
    {
        Assert.Equal(expected, RomanConverter.RomanToInt(roman));
    }

    [Theory]
    [InlineData("VI", 6)]
    [InlineData("XII", 12)]
    [InlineData("XIV", 14)]
    [InlineData("XXVII", 27)]
    [InlineData("LVIII", 58)]
    [InlineData("MCMXCIV", 1994)]
    [InlineData("MMXXVI", 2026)]
    [InlineData("MMMCMXCIX", 3999)]
    public void ComplexRomanNumerals_ShouldReturnExpectedValue(
        string roman,
        int expected)
    {
        Assert.Equal(expected, RomanConverter.RomanToInt(roman));
    }

    [Fact]
    public void NullInput_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            RomanConverter.RomanToInt(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("iv")]
    [InlineData("xii")]
    [InlineData("Mm")]
    public void InvalidInput_ShouldThrowArgumentException(string roman)
    {
        Assert.Throws<ArgumentException>(() =>
            RomanConverter.RomanToInt(roman));
    }
}