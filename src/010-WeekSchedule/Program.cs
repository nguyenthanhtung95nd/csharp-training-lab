/*
 * ============================================================================
 * Exercise 010 - Week Schedule
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a WeekSchedule class using two custom indexers.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Indexer #1 accepts DayOfWeek.
 * - Indexer #2 accepts string.
 * - String indexer should ignore casing.
 * - Invalid day names must throw ArgumentException.
 * - Return null when no note exists.
 * ============================================================================
 */

public class WeekSchedule
{
    public string? this[DayOfWeek day]
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    public string? this[string day]
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 010");
    }
}