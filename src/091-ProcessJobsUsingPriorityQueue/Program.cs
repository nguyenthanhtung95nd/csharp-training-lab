/*
 * ============================================================================
 * Exercise 091 - Process Jobs Using PriorityQueue
 *
 * Description
 * ----------------------------------------------------------------------------
 * Process a list of jobs based on their priority using PriorityQueue<TElement,
 * TPriority>.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement ProcessJobs().
 *
 * - Input:
 *      List<Job> jobs
 *
 * - Return:
 *      List<string>
 *
 * - Throw ArgumentNullException if jobs is null.
 *   (already implemented)
 *
 * - Enqueue every job into a PriorityQueue<Job, int>.
 *
 * - Lower priority value means higher priority.
 *
 * - Dequeue every job and return a list containing the job names
 *   in the order they are processed.
 *
 * - If multiple jobs have the same priority,
 *   they may appear in any order.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * jobs =
 * [
 *     ("Deploy", 3),
 *     ("Backup", 1),
 *     ("Test", 2)
 * ]
 *
 * =>
 *
 * ["Backup", "Test", "Deploy"]
 * ============================================================================
 */

public static class JobQueue
{
    public static List<string> ProcessJobs(List<Job> jobs)
    {
        throw new NotImplementedException();
    }
}

public record Job(string Name, int Priority);

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 091");
    }
}