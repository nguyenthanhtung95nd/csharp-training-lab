using Xunit;

public class TemperatureConverterTests
{
    [Fact]
    public void Constructor_Sets_Kelvin()
    {
        var converter = new TemperatureConverter(300);

        Assert.Equal(
            300,
            converter.Kelvin,
            3);
    }

    [Fact]
    public void Celsius_Getter_Returns_Correct_Value()
    {
        var converter = new TemperatureConverter(273.15);

        Assert.Equal(
            0,
            converter.Celsius,
            3);
    }

    [Fact]
    public void Celsius_Setter_Updates_Kelvin()
    {
        var converter = new TemperatureConverter(273.15);

        converter.Celsius = 100;

        Assert.Equal(
            373.15,
            converter.Kelvin,
            3);
    }

    [Fact]
    public void Negative_Celsius_Is_Supported()
    {
        var converter = new TemperatureConverter(0);

        converter.Celsius = -273.15;

        Assert.Equal(
            0,
            converter.Kelvin,
            3);
    }

    [Fact]
    public void Kelvin_And_Celsius_Remain_In_Sync()
    {
        var converter = new TemperatureConverter(310);

        converter.Celsius = 50;

        Assert.Equal(
            50,
            converter.Celsius,
            3);

        Assert.Equal(
            323.15,
            converter.Kelvin,
            3);
    }
}