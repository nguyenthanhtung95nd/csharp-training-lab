using Xunit;

public class TimeDurationTests
{
    [Fact]
    public void Implicit_Conversion_To_TimeSpan()
    {
        TimeDuration duration = new(90);

        TimeSpan span = duration;

        Assert.Equal(90, span.TotalSeconds);
    }

    [Fact]
    public void Explicit_Conversion_To_TimeDuration()
    {
        TimeSpan span = TimeSpan.FromSeconds(125);

        var duration = (TimeDuration)span;

        Assert.Equal(125, duration.Seconds);
    }

    [Fact]
    public void Explicit_Conversion_Truncates_Fraction()
    {
        TimeSpan span = TimeSpan.FromSeconds(12.9);

        var duration = (TimeDuration)span;

        Assert.Equal(12, duration.Seconds);
    }

    [Fact]
    public void Zero_Seconds_Works()
    {
        TimeDuration duration = new(0);

        TimeSpan span = duration;

        Assert.Equal(TimeSpan.Zero, span);
    }
}