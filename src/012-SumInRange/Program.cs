/*
 * ============================================================================
 * Exercise 012 - Sum In Range
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement the SumInRange method.
 *
 * Return the sum of all numbers from the start index (inclusive)
 * to the end index (exclusive).
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Use the params keyword.
 * - Clamp start to 0 if it is negative.
 * - Clamp end to numbers.Length if it is greater than the length.
 * - If start >= end, return 0.
 *
 * Example
 * ----------------------------------------------------------------------------
 * SumInRange(1, 4, 5, 10, 15, 20, 25, 30)
 * => 45
 * ============================================================================
 */

public static class SumInRange
{
    public static int Execute(int start, int end, params int[] numbers)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 012");
    }
}