using Xunit;

public class CalculateTotalBreakTimeTests
{
    [Fact]
    public void Returns_Total_Break_Time_For_Multiple_Breaks()
    {
        var breaks = new List<(DateTime Start, DateTime End)>
        {
            (
                new DateTime(2026, 1, 1, 9, 0, 0),
                new DateTime(2026, 1, 1, 9, 15, 0)
            ),
            (
                new DateTime(2026, 1, 1, 12, 0, 0),
                new DateTime(2026, 1, 1, 12, 30, 0)
            ),
            (
                new DateTime(2026, 1, 1, 15, 0, 0),
                new DateTime(2026, 1, 1, 15, 10, 0)
            )
        };

        var result = CalculateTotalBreakTime.Execute(breaks);

        Assert.Equal(TimeSpan.FromMinutes(55), result);
    }

    [Fact]
    public void Returns_Zero_When_No_Breaks()
    {
        var result = CalculateTotalBreakTime.Execute(new());

        Assert.Equal(TimeSpan.Zero, result);
    }

    [Fact]
    public void Returns_Single_Break_Duration()
    {
        var breaks = new List<(DateTime Start, DateTime End)>
        {
            (
                new DateTime(2026, 1, 1, 10, 0, 0),
                new DateTime(2026, 1, 1, 10, 45, 0)
            )
        };

        var result = CalculateTotalBreakTime.Execute(breaks);

        Assert.Equal(TimeSpan.FromMinutes(45), result);
    }
}