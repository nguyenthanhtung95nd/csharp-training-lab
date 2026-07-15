/*
 * ============================================================================
 * Exercise 007 - Calculate Shipping Cost
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement the CalculateShippingCost method.
 *
 * Shipping Rules
 * ----------------------------------------------------------------------------
 * - If order total < 50 and customer is NOT premium -> return 10
 * - If order total < 50 and customer IS premium -> return 5
 * - If order total >= 50 and customer is NOT premium -> return 5
 * - If order total >= 50 and customer IS premium -> return 0
 *
 * Bonus
 * ----------------------------------------------------------------------------
 * Solve using a switch expression with when clauses.
 * ============================================================================
 */

public static class CalculateShippingCost
{
    public static decimal Execute(decimal orderTotal, bool isPremiumMember)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 007");
    }
}