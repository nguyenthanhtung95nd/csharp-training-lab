using Xunit;

public class TryExtractDateComponentsTests
{
    [Fact]
    public void Returns_True_For_Valid_Date()
    {
        var success = TryExtractDateComponents.Execute(
            "2026-07-07",
            out var year,
            out var month,
            out var day);

        Assert.True(success);
        Assert.Equal(2026, year);
        Assert.Equal(7, month);
        Assert.Equal(7, day);
    }

    [Fact]
    public void Returns_False_For_Invalid_Date()
    {
        var success = TryExtractDateComponents.Execute(
            "invalid-date",
            out var year,
            out var month,
            out var day);

        Assert.False(success);
        Assert.Equal(0, year);
        Assert.Equal(0, month);
        Assert.Equal(0, day);
    }

    [Fact]
    public void Returns_False_For_Empty_String()
    {
        var success = TryExtractDateComponents.Execute(
            string.Empty,
            out var year,
            out var month,
            out var day);

        Assert.False(success);
        Assert.Equal(0, year);
        Assert.Equal(0, month);
        Assert.Equal(0, day);
    }
}