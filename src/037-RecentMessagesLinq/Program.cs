/*
 * ============================================================================
 * Exercise 037 - Recent Messages with LINQ
 *
 * Description
 * ----------------------------------------------------------------------------
 * Return all messages sorted from newest to oldest and format each message.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Throw ArgumentNullException if messages is null.
 * - Sort messages by Timestamp descending.
 * - Return each message formatted as:
 *
 *      yyyy-MM-dd HH:mm:ss - [CONTENT]
 *
 * - Use LINQ.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * 2025-01-01 08:30:00
 * Hello
 *
 * =>
 *
 * "2025-01-01 08:30:00 - Hello"
 * ============================================================================
 */

using System;
using System.Collections.Generic;

public static class RecentMessagesLinq
{
    public static IEnumerable<string> GetRecentMessages(
        IEnumerable<Message> messages)
    {
        if (messages is null)
            throw new ArgumentNullException(nameof(messages));

        // TODO:
        throw new NotImplementedException();
    }
}

public class Message
{
    public string Content { get; }

    public DateTime Timestamp { get; }

    public Message(
        string content,
        DateTime timestamp)
    {
        Content = content;
        Timestamp = timestamp;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 037");
    }
}