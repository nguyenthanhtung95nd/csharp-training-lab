/*
 * ============================================================================
 * Exercise 085 - Calculate Weighted Average With Nullable Values
 *
 * Description
 * ----------------------------------------------------------------------------
 * Calculate the weighted average of a collection of nullable values.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement WeightedAverage().
 *
 * - Input:
 *      List<(double? value, double weight)> data
 *
 * - Return:
 *      double
 *
 * - Throw ArgumentNullException if data is null.
 *
 * - Ignore any entry whose value is null.
 *
 * - If all values are null, throw:
 *      ArgumentException("All values are null.")
 *
 * - If the total weight of all non-null values is zero, throw:
 *      ArgumentException("Sum of weights must be greater than zero.")
 *
 * - Weighted average formula:
 *
 *      Σ(value × weight) / Σ(weight)
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * [(10,2),(20,3)]
 *
 * =>
 *
 * 16
 *
 * [(10,2),(null,5),(20,3)]
 *
 * =>
 *
 * 16
 *
 * [(null,2),(null,5)]
 *
 * =>
 *
 * throws ArgumentException
 * ============================================================================
 */

public static class NullableMath
{
    public static double WeightedAverage(
        List<(double? value, double weight)> data)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 085");
    }
}