/*
 * ============================================================================
 * Exercise 093 - Join Orders With Customers
 *
 * Description
 * ----------------------------------------------------------------------------
 * Perform an inner join between orders and customers using CustomerId.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement JoinOrdersWithCustomers().
 *
 * - Input:
 *      List<Order> orders
 *      List<Customer> customers
 *
 * - Return:
 *      List<(int OrderId, int CustomerId, string CustomerName)>
 *
 * - Throw ArgumentNullException if orders is null.
 *   (already implemented)
 *
 * - Throw ArgumentNullException if customers is null.
 *   (already implemented)
 *
 * - Return one tuple for every order that has a matching customer.
 *
 * - Join should be performed using CustomerId.
 *
 * - If no matching customer exists for an order,
 *   that order should not appear in the result.
 *
 * - If there are no matches, return an empty list.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * Orders
 * -------
 * (1, 100, 250)
 * (2, 101, 300)
 * (3, 999, 150)
 *
 * Customers
 * ----------
 * (100, "Alice")
 * (101, "Bob")
 *
 * =>
 *
 * (1, 100, "Alice")
 * (2, 101, "Bob")
 * ============================================================================
 */

public static class OrderQueries
{
    public static List<(int OrderId, int CustomerId, string CustomerName)>
        JoinOrdersWithCustomers(
            List<Order> orders,
            List<Customer> customers)
    {
        throw new NotImplementedException();
    }
}

public record Order(int OrderId, int CustomerId, decimal Amount);

public record Customer(int CustomerId, string Name);

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 093");
    }
}