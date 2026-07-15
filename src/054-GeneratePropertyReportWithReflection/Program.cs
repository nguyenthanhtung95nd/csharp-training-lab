/*
 * ============================================================================
 * Exercise 054 - Generate Property Report With Reflection
 *
 * Description
 * ----------------------------------------------------------------------------
 * Generate a report listing all public properties of a given type.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement DescribeProperties(Type type).
 *
 * - Return a string containing one line for each public property.
 *
 * - Each line should follow this format:
 *
 *      PropertyName: PropertyType
 *
 * - Use reflection instead of hardcoding any property names.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * public class Person
 * {
 *     public string Name { get; set; }
 *     public int Age { get; set; }
 * }
 *
 * =>
 *
 * Name: System.String
 * Age: System.Int32
 * ============================================================================
 */

using System.Reflection;

public static class TypeReporter
{
    public static string DescribeProperties(Type type)
    {
        throw new NotImplementedException();
    }
}

public class Person
{
    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 054");
    }
}