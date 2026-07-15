/*
 * ============================================================================
 * Exercise 059 - Reverse Generic Array
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a generic method that returns a new array containing the elements
 * of the input array in reverse order.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement:
 *
 *      T[] ReverseArray<T>(T[] input)
 *
 * - The method must be generic.
 * - It must work for int[], string[], and any other array type.
 * - Do NOT modify the original array.
 * - Return a brand new array with the elements reversed.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * ReverseArray(new[] {1,2,3})
 * => [3,2,1]
 *
 * ReverseArray(new[] {"A","B","C"})
 * => ["C","B","A"]
 *
 * ReverseArray(Array.Empty<int>())
 * => []
 * ============================================================================
 */

public static class ArrayUtils
{
    public static T[] ReverseArray<T>(T[] input)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 059");
    }
}