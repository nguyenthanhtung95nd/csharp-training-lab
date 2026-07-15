/*
 * ============================================================================
 * Exercise 033 - Fibonacci Iterator
 *
 * Description
 * ----------------------------------------------------------------------------
 * Generate Fibonacci numbers using an iterator method.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Use yield return.
 * - Sequence starts with:
 *      0, 1, 1, 2, 3, 5...
 * - Stop when the next number would exceed cap.
 * - If cap is negative, return an empty sequence.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * cap = -1
 * => []
 *
 * cap = 0
 * => [0]
 *
 * cap = 5
 * => [0,1,1,2,3,5]
 *
 * cap = 10
 * => [0,1,1,2,3,5,8]
 * ============================================================================
 */

public static class FibonacciIterator
{
    public static IEnumerable<int> GetFibonacciSequence(int cap)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 033");
    }
}