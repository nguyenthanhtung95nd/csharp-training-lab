/*
 * ============================================================================
 * Exercise 076 - Paginate a List of Items
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement GetPage<T>() that returns the items belonging to a given page.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Input:
 *      List<T> items
 *      int pageNumber
 *      int pageSize
 *
 * Return:
 *      List<T>
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Page numbering is 1-based.
 * - Page 1 contains the first pageSize items.
 * - Page 2 contains the next pageSize items.
 * - If the page exceeds available items, return an empty list.
 * - Preserve the original ordering.
 *
 * Validation
 * ----------------------------------------------------------------------------
 * - Throw ArgumentNullException if items is null.
 * - Throw ArgumentException if pageNumber <= 0.
 * - Throw ArgumentException if pageSize <= 0.
 *
 * Example
 * ----------------------------------------------------------------------------
 *
 * items = [1,2,3,4,5,6,7,8,9]
 *
 * pageSize = 3
 *
 * page 1 => [1,2,3]
 * page 2 => [4,5,6]
 * page 3 => [7,8,9]
 * page 4 => []
 * ============================================================================
 */

using System;
using System.Collections.Generic;

public static class Paginator
{
    public static List<T> GetPage<T>(
        List<T> items,
        int pageNumber,
        int pageSize)
    {
        if (items is null)
        {
            throw new ArgumentNullException(
                nameof(items),
                "Items cannot be null.");
        }

        if (pageNumber <= 0)
        {
            throw new ArgumentException(
                "Page number must be greater than zero.",
                nameof(pageNumber));
        }

        if (pageSize <= 0)
        {
            throw new ArgumentException(
                "Page size must be greater than zero.",
                nameof(pageSize));
        }

        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 076");
    }
}