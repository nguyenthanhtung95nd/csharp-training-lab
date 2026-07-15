/*
 * ============================================================================
 * Exercise 028 - Generic Pair
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a generic Pair<T> class.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * - Read-only properties:
 *      First
 *      Second
 *
 * - Constructor to initialize both values.
 *
 * - Swap() exchanges the two values.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * var pair = new Pair<int>(1, 2);
 *
 * pair.First == 1
 * pair.Second == 2
 *
 * pair.Swap();
 *
 * pair.First == 2
 * pair.Second == 1
 * ============================================================================
 */

public class Pair<T>
{
    public T First { get; private set; }

    public T Second { get; private set; }

    public Pair(T first, T second)
    {
        throw new NotImplementedException();
    }

    public void Swap()
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 028");
    }
}