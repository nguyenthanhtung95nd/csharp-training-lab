using Xunit;

public class BookCopyConstructorTests
{
    [Fact]
    public void Throws_When_Source_Is_Null()
    {
        Assert.Throws<ArgumentNullException>(
            () => new Book((Book)null!));
    }

    [Fact]
    public void Copies_Title()
    {
        var original =
            new Book(
                "Clean Code",
                "Robert C. Martin",
                2008);

        var copy = new Book(original);

        Assert.Equal(
            original.Title,
            copy.Title);
    }

    [Fact]
    public void Copies_Author()
    {
        var original =
            new Book(
                "Clean Code",
                "Robert C. Martin",
                2008);

        var copy = new Book(original);

        Assert.Equal(
            original.Author,
            copy.Author);
    }

    [Fact]
    public void Copies_Publish_Year()
    {
        var original =
            new Book(
                "Clean Code",
                "Robert C. Martin",
                2008);

        var copy = new Book(original);

        Assert.Equal(
            original.PublishYear,
            copy.PublishYear);
    }

    [Fact]
    public void Creates_New_Instance()
    {
        var original =
            new Book(
                "Clean Code",
                "Robert C. Martin",
                2008);

        var copy = new Book(original);

        Assert.False(
            ReferenceEquals(original, copy));
    }
}