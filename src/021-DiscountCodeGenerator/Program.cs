/*
 * ============================================================================
 * Exercise 021 - Discount Code Generator
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement DiscountCodeGenerator.
 *
 * Generate a random discount code using the supplied IRandom.
 *
 * Allowed characters:
 *
 * ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - The generated string must have the requested length.
 * - Characters are selected randomly.
 * - Use StringBuilder.
 * - Do NOT instantiate Random directly.
 * ============================================================================
 */

public interface IRandom
{
    int Next(int maxValue);
}

public class DiscountCodeGenerator
{
    private const string AllowedCharacters =
        "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    private readonly IRandom _random;

    public DiscountCodeGenerator(IRandom random)
    {
        _random = random;
    }

    public string GenerateDiscountCode(int length)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 021");
    }
}