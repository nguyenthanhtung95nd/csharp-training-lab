/*
 * ============================================================================
 * Exercise 016 - Message Formatter
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement two message formatters.
 *
 * ShoutFormatter
 *  - Trim the message.
 *  - Convert to upper case.
 *  - Return:
 *
 *      SHOUT: HELLO!!!
 *
 * WhisperFormatter
 *  - Trim the message.
 *  - Convert to lower case.
 *  - Return:
 *
 *      whisper: (hello)
 *
 * Both classes must implement IMessageFormatter.
 * ============================================================================
 */

public interface IMessageFormatter
{
    string Format(string message);
}

public class ShoutFormatter : IMessageFormatter
{
    public string Format(string message)
    {
        throw new NotImplementedException();
    }
}

public class WhisperFormatter : IMessageFormatter
{
    public string Format(string message)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 016");
    }
}