/*
 * ============================================================================
 * Exercise 089 - Transform And Log Using Delegates
 *
 * Description
 * ----------------------------------------------------------------------------
 * Apply a transformation function to each number in a list, log both the
 * original and transformed values, and return the transformed results.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement TransformAndLog().
 *
 * - Input:
 *      List<int> numbers
 *      Func<int, int> transform
 *      Action<int, int> log
 *
 * - Return:
 *      List<int>
 *
 * - Throw ArgumentNullException if:
 *      - numbers is null
 *      - transform is null
 *      - log is null
 *   (already implemented)
 *
 * - For every number:
 *      1. Apply transform().
 *      2. Call log(originalValue, transformedValue).
 *      3. Store the transformed value in the result list.
 *
 * - Preserve the original order.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * numbers = [1,2,3]
 * transform = x => x * 2
 *
 * log calls:
 * (1,2)
 * (2,4)
 * (3,6)
 *
 * =>
 *
 * [2,4,6]
 * ============================================================================
 */

public static class DelegatePractice
{
    public static List<int> TransformAndLog(
        List<int> numbers,
        Func<int, int> transform,
        Action<int, int> log)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 089");
    }
}