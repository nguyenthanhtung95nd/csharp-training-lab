/*
 * ============================================================================
 * Exercise 034 - Calculate Discounted Price
 *
 * Description
 * ----------------------------------------------------------------------------
 * Calculate the final product price after applying a discount and tax.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - basePrice must be >= 0.
 * - discountPercentage must be between 0 and 100.
 * - Throw ArgumentOutOfRangeException when validation fails.
 * - Apply discount first.
 * - Apply tax by using ApplyTax().
 * - Luxury goods use an additional 9% tax.
 * - Basic goods use only the default tax.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * Basic, 100, 10%
 * => 96.30
 *
 * Luxury, 100, 10%
 * => 104.40
 * ============================================================================
 */

public enum GoodsType
{
    Basic,
    Luxury
}

public static class CalculateDiscountedPrice
{
    private const int BasicGoodsTax = 7;
    private const int LuxuryGoodsExtraTax = 9;

    public static decimal Calculate(
        decimal basePrice,
        GoodsType goodsType,
        decimal discountPercentage = 10m)
    {
        throw new NotImplementedException();
    }

    public static decimal ApplyTax(
        decimal amount,
        decimal extraTax = 0m)
    {
        var taxRate = BasicGoodsTax + extraTax;

        if (amount < 0 || taxRate < 0)
            throw new ArgumentOutOfRangeException();

        return amount * (1 + taxRate / 100m);
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 034");
    }
}