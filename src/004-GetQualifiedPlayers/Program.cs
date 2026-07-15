/*
 * ============================================================================
 * Exercise 004 - Get Qualified Players
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement the GetQualifiedPlayers method that takes a dictionary
 * of player names and their scores.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - A player qualifies if their score is at least 50.
 * - Stop processing immediately when a score is 100 or greater.
 * - Players who qualified before the first score >= 100
 *   should still be included.
 *
 * Example
 * ----------------------------------------------------------------------------
 * Input:
 *
 * {
 *     { "Alice", 75 },
 *     { "Bob", 42 },
 *     { "Charlie", 80 },
 *     { "David", 100 },
 *     { "Emma", 95 }
 * }
 *
 * Output:
 *
 * [ "Alice", "Charlie" ]
 * ============================================================================
 */

public static class GetQualifiedPlayers
{
    public static List<string> Execute(Dictionary<string, int> players)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 004");
    }
}