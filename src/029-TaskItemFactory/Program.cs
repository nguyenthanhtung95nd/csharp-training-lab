/*
 * ============================================================================
 * Exercise 029 - Task Item Factory
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a TaskItem class.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * - Read-only Id property (Guid)
 * - Read-only Description property
 * - Static factory method Create(string description)
 * - Create() generates a new Guid.
 * - Override ToString()
 *
 * Example
 * ----------------------------------------------------------------------------
 *
 * var task = TaskItem.Create("Fix login bug");
 *
 * task.Description == "Fix login bug"
 *
 * task.ToString()
 * =>
 * Task [12345678]: Fix login bug
 * ============================================================================
 */

public class TaskItem
{
    public Guid Id { get; }

    public string Description { get; }

    private TaskItem(Guid id, string description)
    {
        throw new NotImplementedException();
    }

    public static TaskItem Create(string description)
    {
        throw new NotImplementedException();
    }

    public override string ToString()
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 029");
    }
}