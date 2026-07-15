using FluentAssertions;

namespace ThresholdCounterEvent.Tests;

public class ThresholdCounterTests
{
    [Fact]
    public void Increment_ShouldIncreaseCount()
    {
        var counter = new ThresholdCounter(3);

        counter.Increment();
        counter.Increment();

        counter.Count.Should().Be(2);
    }

    [Fact]
    public void ThresholdExceeded_ShouldFire_WhenThresholdIsExceeded()
    {
        var counter = new ThresholdCounter(2);

        var fired = false;

        counter.ThresholdExceeded += (_, _) => fired = true;

        counter.Increment();
        counter.Increment();
        counter.Increment();

        fired.Should().BeTrue();
    }

    [Fact]
    public void ThresholdExceeded_ShouldFireOnlyOnce()
    {
        var counter = new ThresholdCounter(1);

        var count = 0;

        counter.ThresholdExceeded += (_, _) => count++;

        counter.Increment(); // Count = 1
        counter.Increment(); // Count = 2 -> Fire
        counter.Increment(); // Count = 3
        counter.Increment(); // Count = 4

        count.Should().Be(1);
    }

    [Fact]
    public void ThresholdExceeded_ShouldNotFire_BeforeThresholdIsExceeded()
    {
        var counter = new ThresholdCounter(3);

        var fired = false;

        counter.ThresholdExceeded += (_, _) => fired = true;

        counter.Increment();
        counter.Increment();
        counter.Increment();

        fired.Should().BeFalse();
    }
}