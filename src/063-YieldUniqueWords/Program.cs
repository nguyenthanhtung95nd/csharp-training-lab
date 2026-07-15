/*
 * ============================================================================
 * Exercise 063 - Yield Unique Words Until Duplicate
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement GetUniqueWords() using yield return.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement:
 *
 *      IEnumerable<string> GetUniqueWords(List<string> words)
 *
 * - Throw ArgumentNullException if words is null.
 *
 * - Yield each unique word in order.
 *
 * - Stop immediately when the first duplicate word is encountered.
 *
 * - Do NOT include the duplicate word.
 *
 * - Ignore all remaining words after the duplicate.
 *
 * - Use lazy evaluation (yield return).
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * ["apple","banana","orange"]
 *
 * =>
 * apple
 * banana
 * orange
 *
 * ------------------------------------
 *
 * ["apple","banana","apple","orange"]
 *
 * =>
 * apple
 * banana
 *
 * (stop before second "apple")
 *
 * ------------------------------------
 *
 * ["apple","apple","banana"]
 *
 * =>
 * apple
 *
 * ============================================================================
 */

using System.Collections.Generic;

public static class Exercise
{
    public static IEnumerable<string> GetUniqueWords(List<string> words)
    {
        if (words == null)
            throw new ArgumentNullException(nameof(words));

        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 063");
    }
}