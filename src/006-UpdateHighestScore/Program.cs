/*
 * ============================================================================
 * Exercise 006 - Update Highest Score
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement the UpdateHighestScore method that updates the highest
 * score recorded in a player's statistics.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - If player is null, do nothing.
 * - If player.Statistics is null, do nothing.
 * - If HighestScore is null, set it to newScore.
 * - If HighestScore is lower than newScore, update it.
 * - Otherwise, leave the value unchanged.
 * ============================================================================
 */

public class Player
{
    public PlayerStatistics? Statistics { get; set; }
}

public class PlayerStatistics
{
    public int? HighestScore { get; set; }
}

public static class UpdateHighestScore
{
    public static void Execute(Player? player, int newScore)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 006");
    }
}