/*
 * ============================================================================
 * Exercise 068 - Merge Two User Collections With Unique Emails
 *
 * Description
 * ----------------------------------------------------------------------------
 * Merge two collections of User objects while keeping only unique email
 * addresses.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement MergeUniqueEmails().
 *
 * Input:
 *      IEnumerable<User> users1
 *      IEnumerable<User> users2
 *
 * User:
 *      int Id
 *      string Email
 *
 * Rules:
 * ----------------------------------------------------------------------------
 * - Users are considered duplicates if they have the same Email.
 *
 * - If the same email exists in both collections:
 *      Keep the user from users1.
 *
 * - Preserve order of first appearance.
 *
 * - First process users1.
 * - Then process users2.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * users1:
 *      (1, "john@test.com")
 *      (2, "alice@test.com")
 *
 * users2:
 *      (10, "alice@test.com")
 *      (11, "bob@test.com")
 *
 * Result:
 *      (1, "john@test.com")
 *      (2, "alice@test.com")
 *      (11, "bob@test.com")
 * ============================================================================
 */

public class User
{
    public int Id { get; }
    public string Email { get; }

    public User(int id, string email)
    {
        Id = id;
        Email = email;
    }
}

public static class UserUtils
{
    public static List<User> MergeUniqueEmails(
        IEnumerable<User> users1,
        IEnumerable<User> users2)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 068");
    }
}