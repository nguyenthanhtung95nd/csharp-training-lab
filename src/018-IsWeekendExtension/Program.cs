/*
 * ============================================================================
 * Exercise 018 - IsWeekend Extension
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement an extension method for DayOfWeek.
 *
 * IsWeekend() should return:
 *
 *  Saturday -> true
 *  Sunday   -> true
 *  Otherwise -> false
 *
 * Example
 * ----------------------------------------------------------------------------
 *
 * DayOfWeek.Friday.IsWeekend()
 * => false
 *
 * DayOfWeek.Sunday.IsWeekend()
 * => true
 * ============================================================================
 */

public static class DayOfWeekExtensions
{
    public static bool IsWeekend(this DayOfWeek day)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 018");
    }
}