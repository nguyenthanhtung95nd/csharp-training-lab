/*
 * ============================================================================
 * Exercise 008 - Try Extract Date Components
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement the TryExtractDateComponents method that attempts
 * to parse a date string.
 *
 * If parsing succeeds:
 *   - Return true.
 *   - Set the out parameters to year, month and day.
 *
 * If parsing fails:
 *   - Return false.
 *   - Set all out parameters to zero.
 *
 * Use CultureInfo.InvariantCulture to ensure consistent parsing.
 * ============================================================================
 */

using System.Globalization;

public static class TryExtractDateComponents
{
    public static bool Execute(
        string input,
        out int year,
        out int month,
        out int day)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 008");
    }
}