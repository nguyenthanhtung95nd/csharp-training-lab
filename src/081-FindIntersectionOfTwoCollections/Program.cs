/*
 * ============================================================================
 * Exercise 081 - Find Intersection Of Two Collections
 *
 * Description
 * ----------------------------------------------------------------------------
 * Find employees whose full names also appear in a volunteer collection.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement GetEmployeesWhoAreVolunteers().
 *
 * - Input:
 *      IEnumerable<Employee> employees
 *      IEnumerable<Volunteer> volunteers
 *
 * - Return:
 *      List<Employee>
 *
 * - Match employees and volunteers by full name:
 *      Employee.FirstName + " " + Employee.LastName
 *      Volunteer.First + " " + Volunteer.Last
 *
 * - Return every employee whose full name exists in the volunteer collection.
 *
 * - Preserve the original order of employees.
 *
 * - If no names match, return an empty list.
 *
 * - Throw ArgumentNullException if either input is null.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * Employees:
 * John Smith
 * Alice Brown
 * Bob White
 *
 * Volunteers:
 * Alice Brown
 * Tom Green
 *
 * =>
 * Alice Brown
 * ============================================================================
 */

public record Employee(string FirstName, string LastName);

public record Volunteer(string First, string Last);

public static class EmployeeMatcher
{
    public static List<Employee> GetEmployeesWhoAreVolunteers(
        IEnumerable<Employee> employees,
        IEnumerable<Volunteer> volunteers)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 081");
    }
}