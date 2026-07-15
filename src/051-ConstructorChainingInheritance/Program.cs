/*
 * ============================================================================
 * Exercise 051 - Constructor Chaining with Inheritance
 *
 * Description
 * ----------------------------------------------------------------------------
 * Complete the constructors for Employee and Manager using constructor
 * chaining and inheritance.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Employee:
 * - Existing constructor accepts name and id.
 * - Add a second constructor that accepts only name.
 * - The second constructor must set id to 0.
 * - Use constructor chaining instead of duplicating code.
 *
 * Manager:
 * - Inherits from Employee.
 * - Add a constructor accepting:
 *      string name,
 *      string department
 *   and set id to 0.
 *
 * - Add a constructor accepting:
 *      string name,
 *      int id,
 *      string department
 *
 * - Use constructor chaining and base constructors.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * var employee = new Employee("John");
 * employee.Name == "John"
 * employee.Id == 0
 *
 * var manager = new Manager("Alice", "IT");
 * manager.Name == "Alice"
 * manager.Id == 0
 * manager.Department == "IT"
 *
 * var manager2 = new Manager("Bob", 10, "HR");
 * manager2.Name == "Bob"
 * manager2.Id == 10
 * manager2.Department == "HR"
 * ============================================================================
 */

public class Employee
{
    public string Name { get; }
    public int Id { get; }

    public Employee(string name, int id)
    {
        Name = name;
        Id = id;
    }

    // your code goes here
}

public class Manager : Employee
{
    public string Department { get; }

    // your code goes here
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 051");
    }
}