/*
 * ============================================================================
 * Exercise 061 - Threshold Counter Event
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a counter that raises an event when a threshold is exceeded.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement the ThresholdCounter class.
 *
 * - Constructor accepts an integer threshold.
 *
 * - Public property:
 *      int Count { get; }
 *
 * - Public event:
 *      event EventHandler? ThresholdExceeded;
 *
 * - Public method:
 *      void Increment()
 *
 * Behavior
 * ----------------------------------------------------------------------------
 * - Each call to Increment() increases Count by one.
 * - When Count becomes greater than the threshold for the first time,
 *   raise the ThresholdExceeded event.
 * - The event must only be raised once.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * threshold = 3
 *
 * Increment() -> Count = 1
 * Increment() -> Count = 2
 * Increment() -> Count = 3
 * Increment() -> Count = 4  => Event fires
 * Increment() -> Count = 5  => No event
 * ============================================================================
 */

public class ThresholdCounter
{
    public ThresholdCounter(int threshold)
    {
        throw new NotImplementedException();
    }

    public int Count { get; }

    public event EventHandler? ThresholdExceeded;

    public void Increment()
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 061");
    }
}