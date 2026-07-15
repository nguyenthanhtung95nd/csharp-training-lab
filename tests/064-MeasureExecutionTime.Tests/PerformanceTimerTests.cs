using Xunit;

namespace MeasureExecutionTime.Tests;

public class PerformanceTimerTests
{
    [Fact]
    public void Should_Throw_When_Action_Is_Null()
    {
        Assert.Throws<ArgumentNullException>(
            () => PerformanceTimer.MeasureExecutionTime(null!));
    }

    [Fact]
    public void Should_Execute_Action()
    {
        bool executed = false;

        PerformanceTimer.MeasureExecutionTime(() =>
        {
            executed = true;
        });

        Assert.True(executed);
    }

    [Fact]
    public void Should_Return_Elapsed_Time()
    {
        long elapsed = PerformanceTimer.MeasureExecutionTime(() =>
        {
            Thread.Sleep(100);
        });

        Assert.True(elapsed >= 90);
    }

    [Fact]
    public void Should_Return_NonNegative_Time_For_Fast_Action()
    {
        long elapsed = PerformanceTimer.MeasureExecutionTime(() => { });

        Assert.True(elapsed >= 0);
    }
}