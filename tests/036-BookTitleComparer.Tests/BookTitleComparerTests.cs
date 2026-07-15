using Xunit;

public class BookTitleComparerTests
{
    private readonly BookTitleComparer _comparer = new();

    [Fact]
    public void Returns_Zero_When_Both_Are_Null()
    {
        Assert.Equal(
            0,
            _comparer.Compare(null, null));
    }

    [Fact]
    public void Null_Should_Be_Less_Than_NonNull()
    {
        var book = new Book("C#", 100);

        Assert.True(
            _comparer.Compare(null, book) < 0);
    }

    [Fact]
    public void NonNull_Should_Be_Greater_Than_Null()
    {
        var book = new Book("C#", 100);

        Assert.True(
            _comparer.Compare(book, null) > 0);
    }

    [Fact]
    public void Returns_Zero_For_Same_Title()
    {
        var book1 = new Book("Clean Code", 300);
        var book2 = new Book("Clean Code", 500);

        Assert.Equal(
            0,
            _comparer.Compare(book1, book2));
    }

    [Fact]
    public void Returns_Negative_When_First_Title_Comes_First()
    {
        var book1 = new Book("Apple", 100);
        var book2 = new Book("Zoo", 100);

        Assert.True(
            _comparer.Compare(book1, book2) < 0);
    }

    [Fact]
    public void Returns_Positive_When_First_Title_Comes_After()
    {
        var book1 = new Book("Zoo", 100);
        var book2 = new Book("Apple", 100);

        Assert.True(
            _comparer.Compare(book1, book2) > 0);
    }
}