/*
 * ============================================================================
 * Exercise 015 - Safe Sum
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement the SafeSum method.
 *
 * Return the sum of all integers as a long.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Always return a long.
 * - Prevent integer overflow by accumulating into a long.
 * - The result may exceed int.MaxValue.
 *
 * Example
 * ----------------------------------------------------------------------------
 * SafeSum(1,2,3) => 6L
 *
 * SafeSum(int.MaxValue,1)
 * => 2147483648L
 * ============================================================================
 */

public static class SafeSum
{
    public static long Execute(IEnumerable<int> numbers)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 015");
    }
}