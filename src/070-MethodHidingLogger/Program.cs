/*
 * ============================================================================
 * Exercise 070 - Deprecate a Base Logging Method Using Method Hiding
 *
 * Description
 * ----------------------------------------------------------------------------
 * Practice method hiding using the new keyword.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Logger
 * ----------------------------------------------------------------------------
 * Provides:
 *
 *      void Log(string message)
 *
 * which prints:
 *
 *      [Default] {message}
 *
 * ----------------------------------------------------------------------------
 * AdvancedLogger
 * ----------------------------------------------------------------------------
 * Hide the base Log(string) method using the new keyword.
 *
 * The new method should:
 *
 *      Log(string message)
 *
 * internally call:
 *
 *      Log(message, LogLevel.Info)
 *
 * Also implement:
 *
 *      Log(string message, LogLevel level)
 *
 * which prints:
 *
 *      [Info] message
 *      [Warning] message
 *      [Error] message
 *
 * depending on the log level.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * var logger = new AdvancedLogger();
 *
 * logger.Log("Application started");
 * =>
 * [Info] Application started
 *
 * logger.Log("Disk almost full", LogLevel.Warning);
 * =>
 * [Warning] Disk almost full
 *
 * logger.Log("Unexpected error", LogLevel.Error);
 * =>
 * [Error] Unexpected error
 * ============================================================================
 */

public class Logger
{
    public void Log(string message)
    {
        Console.WriteLine($"[Default] {message}");
    }
}

public enum LogLevel
{
    Info,
    Warning,
    Error
}

public class AdvancedLogger : Logger
{
    // TODO
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 070");
    }
}