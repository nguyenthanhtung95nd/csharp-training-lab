/*
 * ============================================================================
 * Exercise 049 - Sort Array
 *
 * Description
 * ----------------------------------------------------------------------------
 * Sort an integer array in ascending order.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * Implement Sort().
 *
 * - Throw ArgumentNullException if numbers is null.
 * - Sort the array in-place.
 * - Do not return a new array.
 * - You may implement any sorting algorithm
 *   (Bubble Sort is the simplest).
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * {5,2,8,1,9}
 * => {1,2,5,8,9}
 *
 * {}
 * => {}
 * ============================================================================
 */

public static class ArraySorter
{
    public static void Sort(int[] numbers)
    {
        if (numbers is null)
        {
            throw new ArgumentNullException(nameof(numbers));
        }

        // TODO
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 049");
    }
}