/*
 * ============================================================================
 * Exercise 094 - Validate Contest Participants
 *
 * Description
 * ----------------------------------------------------------------------------
 * Validate a list of contest participants.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement ValidateParticipants().
 *
 * - Input:
 *      List<Participant> participants
 *
 * - Return:
 *      bool
 *
 * Return true only if ALL of the following conditions are satisfied:
 *
 * - Every participant is at least 18 years old.
 *
 * - Every participant has a non-empty name.
 *   (not null, empty or whitespace)
 *
 * - Every participant has a non-empty email.
 *   (not null, empty or whitespace)
 *
 * - Every email address is unique.
 *
 * - If participants is null,
 *   throw ArgumentNullException.
 *   (already implemented)
 *
 * - If participants is empty,
 *   return false.
 *   (already implemented)
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * [
 *     ("Alice", 25, "alice@test.com"),
 *     ("Bob", 30, "bob@test.com")
 * ]
 *
 * =>
 * true
 *
 * [
 *     ("Alice", 17, "alice@test.com")
 * ]
 *
 * =>
 * false
 * ============================================================================
 */

public static class ParticipantValidator
{
    public static bool ValidateParticipants(
        List<Participant> participants)
    {
        throw new NotImplementedException();
    }
}

public record Participant(
    string Name,
    int Age,
    string Email);

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 094");
    }
}