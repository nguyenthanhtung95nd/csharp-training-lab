/*
 * ============================================================================
 * Exercise 082 - Product Name Brand Comparer
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a custom equality comparer for Product objects.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement ProductNameBrandComparer : IEqualityComparer<Product>.
 *
 * Products are considered equal when:
 * - Name is equal (case-sensitive)
 * - Brand is equal (case-sensitive)
 *
 * Price should NOT participate in the comparison.
 *
 * Implement:
 * - Equals(Product? x, Product? y)
 * - GetHashCode(Product obj)
 *
 * Rules
 * ----------------------------------------------------------------------------
 * Equals()
 * - Two null values are equal.
 * - One null and one non-null are not equal.
 * - Otherwise compare Name and Brand only.
 *
 * GetHashCode()
 * - Throw ArgumentNullException if obj is null.
 * - Return a hash code based only on Name and Brand.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * Product("iPhone","Apple",1000)
 * ==
 * Product("iPhone","Apple",1200)
 *
 * Product("iPhone","Apple",1000)
 * !=
 * Product("iPhone","Samsung",1000)
 * ============================================================================
 */

using System.Collections.Generic;

public record Product(
    string Name,
    string Brand,
    decimal Price);

public class ProductNameBrandComparer : IEqualityComparer<Product>
{
    public bool Equals(Product? x, Product? y)
    {
        throw new NotImplementedException();
    }

    public int GetHashCode(Product obj)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 082");
    }
}