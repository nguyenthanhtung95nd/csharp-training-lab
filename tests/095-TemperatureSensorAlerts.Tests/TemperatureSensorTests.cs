using Xunit;

public class TemperatureSensorTests
{
    [Fact]
    public void RegisterTemperature_ShouldNotRaiseEvent_WhenThresholdIsNull()
    {
        var sensor = new TemperatureSensor();

        var called = false;

        sensor.OverThreshold += (_, _) => called = true;

        sensor.RegisterTemperature(100);

        Assert.False(called);
    }

    [Fact]
    public void RegisterTemperature_ShouldNotRaiseEvent_WhenValueIsLessThanThreshold()
    {
        var sensor = new TemperatureSensor
        {
            Threshold = 50
        };

        var called = false;

        sensor.OverThreshold += (_, _) => called = true;

        sensor.RegisterTemperature(40);

        Assert.False(called);
    }

    [Fact]
    public void RegisterTemperature_ShouldNotRaiseEvent_WhenValueEqualsThreshold()
    {
        var sensor = new TemperatureSensor
        {
            Threshold = 50
        };

        var called = false;

        sensor.OverThreshold += (_, _) => called = true;

        sensor.RegisterTemperature(50);

        Assert.False(called);
    }

    [Fact]
    public void RegisterTemperature_ShouldRaiseEvent_WhenValueExceedsThreshold()
    {
        var sensor = new TemperatureSensor
        {
            Threshold = 50
        };

        TemperatureEventArgs? args = null;

        sensor.OverThreshold += (_, e) => args = e;

        sensor.RegisterTemperature(75);

        Assert.NotNull(args);
        Assert.Equal(75, args!.Temperature);
    }

    [Fact]
    public void RegisterTemperature_ShouldRaiseEventEveryTime_ValueExceedsThreshold()
    {
        var sensor = new TemperatureSensor
        {
            Threshold = 20
        };

        var count = 0;

        sensor.OverThreshold += (_, _) => count++;

        sensor.RegisterTemperature(21);
        sensor.RegisterTemperature(50);
        sensor.RegisterTemperature(100);

        Assert.Equal(3, count);
    }

    [Fact]
    public void RegisterTemperature_ShouldRaiseEvent_ForNegativeThreshold()
    {
        var sensor = new TemperatureSensor
        {
            Threshold = -10
        };

        TemperatureEventArgs? args = null;

        sensor.OverThreshold += (_, e) => args = e;

        sensor.RegisterTemperature(-5);

        Assert.NotNull(args);
        Assert.Equal(-5, args!.Temperature);
    }
}