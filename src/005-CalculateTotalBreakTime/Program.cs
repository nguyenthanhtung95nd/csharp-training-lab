/*
 * ============================================================================
 * Exercise 005 - Calculate Total Break Time
 *
 * Description
 * ----------------------------------------------------------------------------
 * A company tracks employee breaks using start and end timestamps.
 *
 * Implement the CalculateTotalBreakTime method that receives
 * a list of tuples containing a break start and end DateTime,
 * and returns the total break time as a TimeSpan.
 *
 * Assume every start time is before its corresponding end time.
 *
 * Example
 * ----------------------------------------------------------------------------
 * Input
 *
 * [
 *     (09:00, 09:15),
 *     (12:00, 12:30),
 *     (15:00, 15:10)
 * ]
 *
 * Output
 *
 * 00:55:00
 * ============================================================================
 */

public static class CalculateTotalBreakTime
{
    public static TimeSpan Execute(List<(DateTime Start, DateTime End)> breaks)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 005");
    }
}