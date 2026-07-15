/*
 * ============================================================================
 * Exercise 064 - Measure Execution Time
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a method that measures how long an Action takes to execute.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement:
 *
 *      MeasureExecutionTime(Action action)
 *
 * - Execute the provided Action.
 * - Measure its execution time using System.Diagnostics.Stopwatch.
 * - Return the elapsed time in milliseconds.
 *
 * - Throw ArgumentNullException if action is null.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * Action action = () => Thread.Sleep(100);
 *
 * long elapsed = PerformanceTimer.MeasureExecutionTime(action);
 *
 * elapsed >= 100
 *
 * ============================================================================
 */

using System.Diagnostics;

public static class PerformanceTimer
{
    public static long MeasureExecutionTime(Action action)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 064");
    }
}