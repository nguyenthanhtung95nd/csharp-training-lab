/*
 * ============================================================================
 * Exercise 066 - Analyze Sentence Using ValueTuple
 *
 * Description
 * ----------------------------------------------------------------------------
 * Analyze a sentence and return the result as a named ValueTuple.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement:
 *
 *      AnalyzeSentence(string sentence)
 *
 * Return:
 *
 *      (int WordCount, string LongestWord)
 *
 * - WordCount:
 *      Number of words in the sentence.
 *
 * - LongestWord:
 *      Longest word found.
 *      If multiple words have the same maximum length,
 *      return the first one.
 *
 * - Words are separated by:
 *      ' '
 *      '\t'
 *      '\r'
 *      '\n'
 *
 * - If the sentence is empty or whitespace only:
 *      WordCount = 0
 *      LongestWord = ""
 *
 * - Throw ArgumentNullException if sentence is null.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * "The quick brown fox"
 *
 * =>
 * (4, "quick")
 *
 * "   "
 *
 * =>
 * (0, "")
 *
 * ============================================================================
 */

public static class TextAnalyzer
{
    public static (int WordCount, string LongestWord)
        AnalyzeSentence(string sentence)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 066");
    }
}