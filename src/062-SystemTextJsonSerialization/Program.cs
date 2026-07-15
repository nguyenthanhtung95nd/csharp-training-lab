/*
 * ============================================================================
 * Exercise 062 - Serialize and Deserialize with System.Text.Json
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement helper methods that serialize and deserialize a Person object
 * using System.Text.Json.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement:
 *
 *      string ToJson(Person person)
 *
 *      Person FromJson(string json)
 *
 * - Use System.Text.Json.JsonSerializer.
 * - Serialize a Person instance into JSON.
 * - Deserialize JSON back into a Person instance.
 * - The Person class already contains:
 *      - Name (string)
 *      - Age (int)
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * var person = new Person("John", 30);
 *
 * ToJson(person)
 * =>
 * {"Name":"John","Age":30}
 *
 * FromJson("{\"Name\":\"John\",\"Age\":30}")
 * =>
 * Person(Name="John", Age=30)
 * ============================================================================
 */

using System.Text.Json;

public static class JsonConverterHelper
{
    public static string ToJson(Person person)
    {
        throw new NotImplementedException();
    }

    public static Person FromJson(string json)
    {
        throw new NotImplementedException();
    }
}

public class Person
{
    public string Name { get; }
    public int Age { get; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 062");
    }
}