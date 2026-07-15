/*
 * ============================================================================
 * Exercise 001 - Contains Negative
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement the ContainsNegative method that checks whether
 * a sequence of integers contains at least one negative number.
 *
 * Example
 * ----------------------------------------------------------------------------
 * ContainsNegative(new[] { 5, 3, 0, -1, 7 }) => true
 * ContainsNegative(new[] { 1, 2, 3, 4 }) => false
 * ============================================================================
 */

public static class ContainsNegative
{
    public static bool Execute(IEnumerable<int> numbers)
    {
        foreach (var number in numbers)
        {
            if (number < 0)
                return true;
        }
        return false;
    }
}
public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 001");
    }
}