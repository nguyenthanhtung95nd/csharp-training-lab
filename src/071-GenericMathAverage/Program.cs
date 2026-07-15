/*
 * ============================================================================
 * Exercise 071 - Calculate the Average Using INumber<T>
 *
 * Description
 * ----------------------------------------------------------------------------
 * Practice Generic Math introduced in .NET 7.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement:
 *
 *      CalculateAverage<TNumber>()
 *
 * Input:
 *      TNumber[] numbers
 *
 * where:
 *
 *      TNumber : INumber<TNumber>
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Throw ArgumentNullException if numbers is null.
 *
 * - Throw ArgumentException if the array is empty.
 *
 * - Return the average value.
 *
 * - Do not cast to specific numeric types.
 *
 * - Use only operators provided by INumber<TNumber>.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * int[]
 *      [1,2,3]
 * =>
 *      2
 *
 * double[]
 *      [1.5,2.5]
 * =>
 *      2.0
 *
 * decimal[]
 *      [10,20,30]
 * =>
 *      20
 * ============================================================================
 */

using System.Numerics;

public static class MathUtils
{
    public static TNumber CalculateAverage<TNumber>(
        TNumber[] numbers)
        where TNumber : INumber<TNumber>
    {
        if (numbers == null)
            throw new ArgumentNullException(nameof(numbers));

        if (numbers.Length == 0)
            throw new ArgumentException("Array cannot be empty.");

        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 071");
    }
}