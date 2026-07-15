using Xunit;

public class DayOfWeekExtensionsTests
{
    [Theory]
    [InlineData(DayOfWeek.Saturday, true)]
    [InlineData(DayOfWeek.Sunday, true)]
    [InlineData(DayOfWeek.Monday, false)]
    [InlineData(DayOfWeek.Tuesday, false)]
    [InlineData(DayOfWeek.Wednesday, false)]
    [InlineData(DayOfWeek.Thursday, false)]
    [InlineData(DayOfWeek.Friday, false)]
    public void IsWeekend_Returns_Correct_Result(
        DayOfWeek day,
        bool expected)
    {
        Assert.Equal(expected, day.IsWeekend());
    }
}