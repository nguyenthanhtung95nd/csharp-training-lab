/*
 * ============================================================================
 * Exercise 013 - Separate Objects
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement the SeparateObjects method.
 *
 * Given a list of object values, return:
 *   - A list of all int values.
 *   - A list of all string values.
 *   - The number of unknown values.
 *
 * Unknown values are anything that is neither int nor string.
 *
 * Example
 * ----------------------------------------------------------------------------
 * Input:
 *
 * [1, "hello", true, 5, "world", 3.14]
 *
 * Output:
 *
 * Integers : [1, 5]
 * Strings  : ["hello", "world"]
 * Unknowns : 2
 * ============================================================================
 */

public static class SeparateObjects
{
    public static (
        List<int> Integers,
        List<string> Strings,
        int UnknownCount)
        Execute(IEnumerable<object> values)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 013");
    }
}