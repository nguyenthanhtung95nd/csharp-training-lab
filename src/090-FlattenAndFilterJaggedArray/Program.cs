/*
 * ============================================================================
 * Exercise 090 - Flatten And Filter Jagged Array
 *
 * Description
 * ----------------------------------------------------------------------------
 * Flatten a jagged string array into a single sequence, clean up each word,
 * filter unwanted entries, remove duplicates, and return the remaining words
 * sorted alphabetically.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement FlattenAndFilterWords().
 *
 * - Input:
 *      string[][] words
 *      int minLength
 *
 * - Return:
 *      List<string>
 *
 * - Throw ArgumentNullException if words is null.
 *   (already implemented)
 *
 * - Throw ArgumentException if minLength <= 0.
 *   (already implemented)
 *
 * - Flatten the jagged array.
 *
 * - Trim each word.
 *
 * - Ignore:
 *      - null
 *      - empty strings
 *      - whitespace-only strings
 *
 * - Only include words whose length is >= minLength.
 *
 * - Remove duplicate words.
 *
 * - Return the result sorted alphabetically.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * [
 *   [" Apple ", "Banana"],
 *   ["Apple", null],
 *   ["  ", "Pear"]
 * ]
 *
 * minLength = 5
 *
 * =>
 *
 * ["Apple", "Banana"]
 * ============================================================================
 */

public static class JaggedArrayUtils
{
    public static List<string> FlattenAndFilterWords(
        string[][] words,
        int minLength)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 090");
    }
}