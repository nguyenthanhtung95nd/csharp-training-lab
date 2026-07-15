/*
 * ============================================================================
 * Exercise 095 - Temperature Sensor Alerts
 *
 * Description
 * ----------------------------------------------------------------------------
 * Simulate a temperature sensor that raises an event whenever the registered
 * temperature exceeds a configurable threshold.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement RegisterTemperature().
 *
 * - Threshold is a nullable double property (double?).
 *
 * - If Threshold is null,
 *   no event should be raised.
 *
 * - If the registered temperature is less than or equal to Threshold,
 *   no event should be raised.
 *
 * - If the registered temperature is greater than Threshold,
 *   raise the OverThreshold event.
 *
 * - The event should pass a TemperatureEventArgs object containing
 *   the registered temperature.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * Threshold = null
 * RegisterTemperature(50)
 *
 * =>
 * Event is NOT raised.
 *
 * Threshold = 30
 * RegisterTemperature(20)
 *
 * =>
 * Event is NOT raised.
 *
 * Threshold = 30
 * RegisterTemperature(35)
 *
 * =>
 * Event is raised.
 * TemperatureEventArgs.Temperature == 35
 * ============================================================================
 */

public class TemperatureSensor
{
    public double? Threshold { get; set; } = null;

    public event EventHandler<TemperatureEventArgs>? OverThreshold;

    public void RegisterTemperature(double value)
    {
        throw new NotImplementedException();
    }
}

public class TemperatureEventArgs : EventArgs
{
    public double Temperature { get; }

    public TemperatureEventArgs(double temperature)
    {
        Temperature = temperature;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 095");
    }
}