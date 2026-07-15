/*
 * ============================================================================
 * Exercise 084 - Convert a String Array to a CSV Line
 *
 * Description
 * ----------------------------------------------------------------------------
 * Convert an array of strings into a single CSV-formatted line.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement ToCsvLine().
 *
 * - Input:
 *      string[] values
 *
 * - Return:
 *      string
 *
 * - Throw ArgumentNullException if values is null.
 *
 * - Trim leading and trailing whitespace from every value.
 *
 * - Ignore null, empty, or whitespace-only values.
 *
 * - Join the remaining values using a comma (",") with no extra spaces.
 *
 * - If no valid values remain, return an empty string.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * ["Alice","Bob","Carol"]
 *
 * =>
 *
 * "Alice,Bob,Carol"
 *
 * [" Alice ",""," Bob ",null,"   ","Carol"]
 *
 * =>
 *
 * "Alice,Bob,Carol"
 *
 * []
 *
 * =>
 *
 * ""
 * ============================================================================
 */

public static class CsvUtil
{
    public static string ToCsvLine(string[] values)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 084");
    }
}