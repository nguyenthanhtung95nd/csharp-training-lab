/*
 * ============================================================================
 * Exercise 087 - Generic Extension Method Double All Values
 *
 * Description
 * ----------------------------------------------------------------------------
 * Create a generic extension method that duplicates every element in a
 * collection while preserving the original order.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement DoubleAll<T>().
 *
 * - Input:
 *      IEnumerable<T> source
 *
 * - Return:
 *      IEnumerable<T>
 *
 * - Throw ArgumentNullException if source is null.
 *
 * - Each element should appear twice consecutively.
 *
 * - Preserve the original order.
 *
 * - Implement using yield return.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * [1,2,3]
 *
 * =>
 *
 * [1,1,2,2,3,3]
 *
 * ["A","B"]
 *
 * =>
 *
 * ["A","A","B","B"]
 *
 * []
 *
 * =>
 *
 * []
 * ============================================================================
 */

public static class EnumerableExtensions
{
    public static IEnumerable<T> DoubleAll<T>(this IEnumerable<T> source)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 087");
    }
}