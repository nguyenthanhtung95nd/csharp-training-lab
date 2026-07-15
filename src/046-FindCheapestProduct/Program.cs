/*
 * ============================================================================
 * Exercise 046 - Find Cheapest Product
 *
 * Description
 * ----------------------------------------------------------------------------
 * Find the cheapest product within a given category.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * Implement FindCheapestInCategory().
 *
 * - Throw ArgumentNullException if products is null.
 * - Throw ArgumentException if category is null or empty.
 * - Return the cheapest product in the specified category.
 * - Return null if no product matches.
 *
 * Hint
 * ----------------------------------------------------------------------------
 * Consider using:
 * - Where()
 * - OrderBy()
 * - FirstOrDefault()
 * or MinBy() (NET 6+)
 * ============================================================================
 */

public record Product(
    string Name,
    string Category,
    decimal Price);

public static class ProductFinder
{
    public static Product? FindCheapestInCategory(
        IEnumerable<Product> products,
        string category)
    {
        if (products is null)
        {
            throw new ArgumentNullException(nameof(products));
        }

        if (string.IsNullOrWhiteSpace(category))
        {
            throw new ArgumentException(
                "Category cannot be null or empty.",
                nameof(category));
        }

        // TODO
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 046");
    }
}