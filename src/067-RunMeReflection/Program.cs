/*
 * ============================================================================
 * Exercise 067 - Find Methods Marked With a Custom Attribute
 *
 * Description
 * ----------------------------------------------------------------------------
 * Create a custom RunMe attribute and use reflection to find all methods
 * marked with it.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Create:
 *
 *      [RunMe]
 *
 * - The attribute can only be applied to methods.
 *
 * Implement:
 *
 *      GetMarkedMethodNames(Type type)
 *
 * - Return the names of all methods decorated with [RunMe].
 *
 * - Return List<string>.
 *
 * - Throw ArgumentNullException if type is null.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * class Sample
 * {
 *     [RunMe]
 *     public void Start() { }
 *
 *     public void Stop() { }
 *
 *     [RunMe]
 *     public void Execute() { }
 * }
 *
 * =>
 * ["Start", "Execute"]
 *
 * ============================================================================
 */

using System.Reflection;

[AttributeUsage(AttributeTargets.Method)]
public sealed class RunMeAttribute : Attribute
{
}

public static class RunMeFinder
{
    public static List<string> GetMarkedMethodNames(Type type)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 067");
    }
}