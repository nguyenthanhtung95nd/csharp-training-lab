/*
 * ============================================================================
 * Exercise 092 - Calculate Employee Income Statistics
 *
 * Description
 * ----------------------------------------------------------------------------
 * Calculate common statistics from a list of employee incomes.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement CalculateIncomeStatistics().
 *
 * - Input:
 *      List<decimal> incomes
 *
 * - Return:
 *      IncomeStatistics
 *
 * The returned statistics must contain:
 *
 * - Average income (mean)
 * - Median income
 * - Mode income
 *      - If multiple values have the same highest frequency,
 *        return the smallest value.
 * - Minimum income
 * - Maximum income
 *
 * - Throw ArgumentNullException if incomes is null.
 *   (already implemented)
 *
 * - Throw ArgumentException if incomes is empty.
 *   (already implemented)
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * incomes = [3000, 5000, 3000, 4000]
 *
 * Average = 3750
 * Median  = 3500
 * Mode    = 3000
 * Min     = 3000
 * Max     = 5000
 * ============================================================================
 */

public static class EmployeeStatistics
{
    public static IncomeStatistics CalculateIncomeStatistics(
        List<decimal> incomes)
    {
        throw new NotImplementedException();
    }
}

public record IncomeStatistics(
    decimal Average,
    decimal Median,
    decimal Mode,
    decimal Minimum,
    decimal Maximum);

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 092");
    }
}