/*
 * ============================================================================
 * Exercise 032 - Ticket Equality
 *
 * Description
 * ----------------------------------------------------------------------------
 * Override Equals() and GetHashCode() so two tickets are equal when both
 * EventName and EventDate are identical.
 *
 * Example
 * ----------------------------------------------------------------------------
 *
 * var first = new Ticket(
 *      "DotNet Conf",
 *      new DateTime(2025,5,1));
 *
 * var second = new Ticket(
 *      "DotNet Conf",
 *      new DateTime(2025,5,1));
 *
 * first.Equals(second) == true
 * ============================================================================
 */

public class Ticket
{
    public string EventName { get; }

    public DateTime EventDate { get; }

    public Ticket(
        string eventName,
        DateTime eventDate)
    {
        EventName = eventName;
        EventDate = eventDate;
    }

    public override bool Equals(object? obj)
    {
        throw new NotImplementedException();
    }

    public override int GetHashCode()
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 032");
    }
}