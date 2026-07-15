/*
 * ============================================================================
 * Exercise 096 - Money Value Object
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement an immutable Money value object that represents an amount together
 * with its currency.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement the Money record.
 *
 * - Money contains:
 *      decimal Amount
 *      string Currency
 *
 * - Throw ArgumentNullException if currency is null.
 *   (already implemented)
 *
 * - Currency should always be stored in uppercase.
 *
 * - Two Money objects are equal when both Amount and Currency are equal.
 *
 * - Overload the + operator.
 *      - Both currencies must match.
 *      - Otherwise throw InvalidOperationException.
 *
 * - Overload the - operator.
 *      - Both currencies must match.
 *      - Otherwise throw InvalidOperationException.
 *
 * - Override ToString() to return:
 *
 *      "{Amount:F2} {Currency}"
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * new Money(10, "usd")
 *
 * =>
 * Amount = 10
 * Currency = "USD"
 *
 * new Money(5, "USD") + new Money(3, "USD")
 *
 * =>
 * 8 USD
 *
 * new Money(10, "USD") - new Money(4, "USD")
 *
 * =>
 * 6 USD
 *
 * new Money(10, "USD") + new Money(2, "EUR")
 *
 * =>
 * InvalidOperationException
 * ============================================================================
 */

public record Money
{
    public decimal Amount { get; }

    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        if (currency is null)
        {
            throw new ArgumentNullException(nameof(currency));
        }

        Amount = amount;
        Currency = currency.ToUpperInvariant();
    }

    // your code goes here
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 096");
    }
}