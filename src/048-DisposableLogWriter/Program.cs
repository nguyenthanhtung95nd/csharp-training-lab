/*
 * ============================================================================
 * Exercise 048 - Disposable Log Writer
 *
 * Description
 * ----------------------------------------------------------------------------
 * Practice using IDisposable and the using statement.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * Complete ProcessMessages().
 *
 * - Throw ArgumentException if logName is null or empty.
 * - Throw ArgumentNullException if messages is null.
 * - Create a LogWriter instance.
 * - Use the using statement so Dispose() is called automatically.
 * - Write every message using WriteMessage().
 *
 * Notes
 * ----------------------------------------------------------------------------
 * Do not call Dispose() manually.
 * ============================================================================
 */

public static class MessageProcessor
{
    public static void ProcessMessages(
        string logName,
        string[] messages)
    {
        if (string.IsNullOrWhiteSpace(logName))
        {
            throw new ArgumentException(
                "Log name cannot be null or empty.",
                nameof(logName));
        }

        if (messages is null)
        {
            throw new ArgumentNullException(nameof(messages));
        }

        // TODO
    }
}

public sealed class LogWriter : IDisposable
{
    public string Name { get; }

    public bool IsDisposed { get; private set; }

    public LogWriter(string name)
    {
        Name = name;
    }

    public void WriteMessage(string message)
    {
        if (IsDisposed)
        {
            throw new ObjectDisposedException(nameof(LogWriter));
        }

        Console.WriteLine($"[{Name}] {message}");
    }

    public void Dispose()
    {
        IsDisposed = true;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 048");
    }
}