/*
 * ============================================================================
 * Exercise 041 - Top N Recent Messages
 *
 * Description
 * ----------------------------------------------------------------------------
 * Return the first N messages from today.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Throw ArgumentNullException if messages is null.
 * - Throw ArgumentOutOfRangeException if n is negative.
 * - Assume the input is already ordered by Timestamp (newest first).
 * - Ignore messages older than today.
 * - Return at most n messages.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * Today:
 *   10:00 -> "A"
 *   09:00 -> "B"
 * Yesterday:
 *   20:00 -> "C"
 *
 * n = 1
 * => ["A"]
 *
 * n = 2
 * => ["A", "B"]
 *
 * n = 10
 * => ["A", "B"]
 * ============================================================================
 */

using System;
using System.Collections.Generic;

public static class TopNRecentMessages
{
    public static IEnumerable<Message> GetTopNRecentMessages(
        IEnumerable<Message> messages,
        int n)
    {
        throw new NotImplementedException();
    }
}

public record Message(
    string Content,
    DateTime Timestamp);

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 041");
    }
}