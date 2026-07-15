using Xunit;

public class CsvUtilTests
{
    [Fact]
    public void ToCsvLine_ShouldJoinValues()
    {
        var values = new[] { "Alice", "Bob", "Carol" };

        var result = CsvUtil.ToCsvLine(values);

        Assert.Equal("Alice,Bob,Carol", result);
    }

    [Fact]
    public void ToCsvLine_ShouldTrimWhitespace()
    {
        var values = new[] { " Alice ", " Bob ", " Carol " };

        var result = CsvUtil.ToCsvLine(values);

        Assert.Equal("Alice,Bob,Carol", result);
    }

    [Fact]
    public void ToCsvLine_ShouldIgnoreNullAndEmptyValues()
    {
        var values = new[] { "Alice", "", " ", null, "Bob" };

        var result = CsvUtil.ToCsvLine(values!);

        Assert.Equal("Alice,Bob", result);
    }

    [Fact]
    public void ToCsvLine_ShouldReturnEmptyString_WhenNoValidValues()
    {
        var values = new[] { "", " ", null };

        var result = CsvUtil.ToCsvLine(values!);

        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void ToCsvLine_ShouldReturnEmptyString_WhenArrayIsEmpty()
    {
        var result = CsvUtil.ToCsvLine(Array.Empty<string>());

        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void ToCsvLine_ShouldThrow_WhenValuesIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            CsvUtil.ToCsvLine(null!));
    }
}