/*
 * ============================================================================
 * Exercise 026 - Time Duration Conversion
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement conversion operators.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * - implicit TimeDuration -> TimeSpan
 * - explicit TimeSpan -> TimeDuration
 *
 * Explicit conversion should truncate fractional seconds.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * TimeDuration duration = new(90);
 *
 * TimeSpan span = duration;
 *
 * TimeDuration result = (TimeDuration)span;
 * ============================================================================
 */

public class TimeDuration
{
    public int Seconds { get; }

    public TimeDuration(int seconds)
    {
        Seconds = seconds;
    }

    public static implicit operator TimeSpan(TimeDuration duration)
    {
        throw new NotImplementedException();
    }

    public static explicit operator TimeDuration(TimeSpan span)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 026");
    }
}