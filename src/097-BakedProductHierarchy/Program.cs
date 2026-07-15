/*
 * ============================================================================
 * Exercise 097 - Baked Product Hierarchy
 *
 * Description
 * ----------------------------------------------------------------------------
 * Design a class hierarchy for baked products.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Create an abstract base class BakedProduct.
 *
 * - Define an abstract method:
 *
 *      string GetBakingInstruction()
 *
 * - Define a virtual read-only property:
 *
 *      string Description
 *
 *   returning:
 *
 *      "A generic baked product"
 *
 *   by default.
 *
 * Create two derived classes:
 *
 *      Bread
 *      Cake
 *
 * Bread:
 * - Override GetBakingInstruction()
 * - Return:
 *
 *      "Bake at 220°C for 30 minutes"
 *
 * - Use the default Description property.
 *
 * Cake:
 * - Override GetBakingInstruction()
 * - Return:
 *
 *      "Bake at 180°C for 45 minutes"
 *
 * - Override Description and return:
 *
 *      "A sweet and festive cake"
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * Bread bread = new Bread();
 *
 * bread.Description
 * =>
 * "A generic baked product"
 *
 * bread.GetBakingInstruction()
 * =>
 * "Bake at 220°C for 30 minutes"
 *
 * Cake cake = new Cake();
 *
 * cake.Description
 * =>
 * "A sweet and festive cake"
 *
 * cake.GetBakingInstruction()
 * =>
 * "Bake at 180°C for 45 minutes"
 * ============================================================================
 */

public abstract class BakedProduct
{
    // your code goes here
}

public class Bread : BakedProduct
{
    // your code goes here
}

public class Cake : BakedProduct
{
    // your code goes here
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 097");
    }
}