/*
 * ============================================================================
 * Exercise 065 - Extract Slice Using Span
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement GetSlice() using Span<char> or ReadOnlySpan<char> instead of
 * Substring().
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement:
 *
 *      GetSlice(string input, int start, int length)
 *
 * - Return a substring starting at 'start' with the specified 'length'.
 *
 * - Use Span<char> / ReadOnlySpan<char> internally.
 *
 * - Do NOT call string.Substring().
 *
 * - Throw ArgumentNullException if input is null.
 *
 * - Throw ArgumentOutOfRangeException if:
 *      - start < 0
 *      - length < 0
 *      - start + length exceeds input length
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * GetSlice("Hello World", 0, 5)
 * => "Hello"
 *
 * GetSlice("Hello World", 6, 5)
 * => "World"
 *
 * GetSlice("abcdef", 2, 3)
 * => "cde"
 * ============================================================================
 */

public static class SpanHelper
{
    public static string GetSlice(
        string input,
        int start,
        int length)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 065");
    }
}