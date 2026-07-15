/*
 * ============================================================================
 * Exercise 022 - Register User Validation
 *
 * Description
 * ----------------------------------------------------------------------------
 * Validate user registration data.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * Username
 * - Cannot be null.
 * - Cannot be empty.
 *
 * Password
 * - Must contain at least 8 characters.
 *
 * Age
 * - Must be between 18 and 120 (inclusive).
 *
 * Email
 * - Must contain '@'.
 *
 * Return
 * ----------------------------------------------------------------------------
 * Return true if every validation succeeds.
 *
 * Throw the appropriate exception otherwise.
 * ============================================================================
 */

public static class RegisterUser
{
    public static bool Execute(
        string? username,
        string password,
        int age,
        string email)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 022");
    }
}