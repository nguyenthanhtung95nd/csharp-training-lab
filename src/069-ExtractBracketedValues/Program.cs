/*
 * ============================================================================
 * Exercise 069 - Extract Values In Brackets Using StringBuilder
 *
 * Description
 * ----------------------------------------------------------------------------
 * Extract all substrings found between square brackets.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement ExtractBracketedValues().
 *
 * Input:
 *      string input
 *
 * Return:
 *      List<string>
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Use StringBuilder to build each extracted value.
 *
 * - Text between '[' and the next ']' should become one item.
 *
 * - Assume brackets are never nested.
 *
 * - Ignore incomplete pairs.
 *
 * - Return an empty list if no valid bracketed values exist.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * "[John][Alice]"
 * =>
 * ["John","Alice"]
 *
 * "Hello [World]!"
 * =>
 * ["World"]
 *
 * "[A][B][C]"
 * =>
 * ["A","B","C"]
 *
 * "[Hello"
 * =>
 * []
 *
 * "No brackets"
 * =>
 * []
 * ============================================================================
 */

using System.Text;

public static class BracketExtractor
{
    public static List<string> ExtractBracketedValues(string input)
    {
        if (input == null)
            throw new ArgumentNullException(nameof(input));

        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 069");
    }
}