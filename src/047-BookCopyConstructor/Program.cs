/*
 * ============================================================================
 * Exercise 047 - Book Copy Constructor
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a copy constructor for the Book class.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - The copy constructor accepts another Book instance.
 * - Copy all property values.
 * - Throw ArgumentNullException if the source Book is null.
 * - The copied object must be a different instance.
 *
 * Example
 * ----------------------------------------------------------------------------
 *
 * var original = new Book("Clean Code", "Robert C. Martin", 2008);
 * var copy = new Book(original);
 *
 * copy should contain the same values as original,
 * but ReferenceEquals(original, copy) must be false.
 * ============================================================================
 */

public class Book
{
    public string Title { get; }

    public string Author { get; }

    public int PublishYear { get; }

    public Book(
        string title,
        string author,
        int publishYear)
    {
        Title = title;
        Author = author;
        PublishYear = publishYear;
    }

    // TODO
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 047");
    }
}