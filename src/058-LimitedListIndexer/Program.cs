/*
 * ============================================================================
 * Exercise 058 - Limited List With Indexer
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a LimitedList class that wraps a List<int>.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement:
 *
 * - Count property
 *      Returns the current number of items.
 *
 * - Add(int item)
 *      Adds an item.
 *      Maximum capacity is 10.
 *      Adding the 11th item throws:
 *
 *          InvalidOperationException
 *          Message:
 *          "Capacity of 10 items exceeded."
 *
 * - Indexer
 *      Allows reading and writing items by index.
 *
 * Notes
 * ----------------------------------------------------------------------------
 * Use a private List<int> internally.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * var list = new LimitedList();
 *
 * list.Add(10);
 * list.Add(20);
 *
 * list.Count
 * => 2
 *
 * list[0]
 * => 10
 *
 * list[1] = 99;
 *
 * list[1]
 * => 99
 *
 * After adding 10 items:
 *
 * list.Add(11);
 *
 * =>
 * throws InvalidOperationException
 * ============================================================================
 */

public class LimitedList
{
    private readonly List<int> _items = new();
    private const int MaxCapacity = 10;

    // TODO:
    // - Count property
    // - Add(int item)
    // - Indexer
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 058");
    }
}