/*
 * ============================================================================
 * Exercise 086 - Capitalize Each Word In a Sentence
 *
 * Description
 * ----------------------------------------------------------------------------
 * Convert a sentence so that every word starts with an uppercase letter
 * followed by lowercase letters.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement CapitalizeWords().
 *
 * - Input:
 *      string sentence
 *
 * - Return:
 *      string
 *
 * - Throw ArgumentNullException if sentence is null.
 *
 * - Words are separated by spaces.
 *
 * - Preserve multiple consecutive spaces exactly as they appear.
 *
 * - For each word:
 *      - First character becomes uppercase.
 *      - Remaining characters become lowercase.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * "hello world"
 *
 * =>
 *
 * "Hello World"
 *
 * "hELLo WoRLD"
 *
 * =>
 *
 * "Hello World"
 *
 * "  hello   world  "
 *
 * =>
 *
 * "  Hello   World  "
 * ============================================================================
 */

public static class TextTransformer
{
    public static string CapitalizeWords(string sentence)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 086");
    }
}