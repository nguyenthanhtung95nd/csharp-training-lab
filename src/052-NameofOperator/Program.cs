/*
 * ============================================================================
 * Exercise 052 - nameof Operator
 *
 * Description
 * ----------------------------------------------------------------------------
 * Generate a description of a Person object without hardcoding the type name
 * or property names.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement Describe() so it returns the following format:
 *
 * "This is a Person with the following properties:
 * Name = John, Age = 30."
 *
 * Do NOT hardcode:
 * - "Person"
 * - "Name"
 * - "Age"
 *
 * Use the nameof operator so the output automatically updates if identifiers
 * are renamed.
 *
 * Example
 * ----------------------------------------------------------------------------
 *
 * var person = new Person("John", 30);
 *
 * person.Describe();
 *
 * Returns:
 * This is a Person with the following properties:
 * Name = John, Age = 30.
 * ============================================================================
 */

public class Person
{
    public string Name { get; }
    public int Age { get; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public string Describe()
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 052");
    }
}