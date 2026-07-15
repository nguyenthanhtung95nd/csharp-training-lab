/*
 * ============================================================================
 * Exercise 050 - Flatten Nested List
 *
 * Description
 * ----------------------------------------------------------------------------
 * Flatten a nested list of integers into a single list while preserving
 * the original order of all elements.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Throw ArgumentNullException if nestedList is null.
 * - Return a List<int>.
 * - Preserve the order of every element.
 * - Empty inner lists are allowed.
 * - The resulting list should contain every integer from every inner list.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * [[1,2],[3],[4,5,6]]
 * => [1,2,3,4,5,6]
 *
 * [[],[1],[]]
 * => [1]
 *
 * []
 * => []
 * ============================================================================
 */

public static class NestedListFlattener
{
    public static List<int> FlattenList(List<List<int>> nestedList)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 050");
    }
}