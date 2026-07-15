/*
 * ============================================================================
 * Exercise 036 - Book Title Comparer
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a custom comparer for Book objects using IComparer<Book>.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Compare books by their Title property.
 * - Return:
 *      < 0 when x comes before y.
 *      = 0 when titles are equal.
 *      > 0 when x comes after y.
 * - A null Book should be considered smaller than any non-null Book.
 * - Two null Books are considered equal.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * "C# in Depth" vs "CLR via C#"
 * => negative
 *
 * "Zoo" vs "Apple"
 * => positive
 *
 * null vs Book
 * => negative
 *
 * Book vs null
 * => positive
 * ============================================================================
 */

using System.Collections.Generic;

public class BookTitleComparer : IComparer<Book>
{
    public int Compare(Book? x, Book? y)
    {
        throw new NotImplementedException();
    }
}

public class Book
{
    public string Title { get; }

    public int PageCount { get; }

    public Book(string title, int pageCount)
    {
        Title = title;
        PageCount = pageCount;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 036");
    }
}