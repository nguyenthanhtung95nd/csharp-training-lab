/*
 * ============================================================================
 * Exercise 025 - Logger Statistics
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a Logger class.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * - Use a static constructor.
 * - Initialize the log counter to 1.
 * - Log() returns:
 *
 *      [1] First message
 *      [2] Second message
 *
 * - Increment the counter after each log.
 * ============================================================================
 */

public static class Logger
{
    private static int _logCounter;

    static Logger()
    {
        throw new NotImplementedException();
    }

    public static string Log(string message)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 025");
    }
}