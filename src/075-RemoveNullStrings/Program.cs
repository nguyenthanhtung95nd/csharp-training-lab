/*
 * ============================================================================
 * Exercise 075 - Remove Null Strings
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement RemoveNulls() that takes a list of nullable strings and returns
 * a new list containing only non-null strings.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Input:
 *      List<string?> input
 *
 * Return:
 *      List<string>
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Remove every null value.
 * - Preserve the original order.
 * - Return a new list.
 * - Do not modify the original list.
 * - Throw ArgumentNullException if input is null.
 *
 * Hint
 * ----------------------------------------------------------------------------
 * Consider using LINQ:
 *      Where(...)
 *      Cast<string>()
 *      OfType<string>()
 *
 * Example
 * ----------------------------------------------------------------------------
 *
 * ["A", null, "B", null, "C"]
 *
 * =>
 *
 * ["A", "B", "C"]
 * ============================================================================
 */

using System;
using System.Collections.Generic;

public static class StringFilter
{
    public static List<string> RemoveNulls(List<string?> input)
    {
        if (input is null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 075");
    }
}