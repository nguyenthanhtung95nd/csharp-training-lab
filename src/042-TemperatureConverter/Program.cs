/*
 * ============================================================================
 * Exercise 042 - Temperature Converter
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a temperature converter using expression-bodied members.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Store the temperature internally in Kelvin.
 * - Implement an expression-bodied constructor.
 * - Implement an expression-bodied read-only Kelvin property.
 * - Implement an expression-bodied Celsius property:
 *      Getter : Kelvin - 273.15
 *      Setter : Celsius + 273.15
 * - Do not use regular property bodies ({ get { ... } }).
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * var converter = new TemperatureConverter(300);
 *
 * converter.Kelvin
 * => 300
 *
 * converter.Celsius
 * => 26.85
 *
 * converter.Celsius = 100;
 *
 * converter.Kelvin
 * => 373.15
 * ============================================================================
 */

using System;

public class TemperatureConverter
{
    private double _kelvin;

    // TODO: Implement using expression-bodied members only.
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 042");
    }
}