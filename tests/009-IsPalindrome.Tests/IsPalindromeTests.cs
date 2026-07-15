using Xunit;

public class IsPalindromeTests
{
    [Theory]
    [InlineData("madam")]
    [InlineData("radar")]
    [InlineData("a")]
    [InlineData("")]
    public void Returns_True_For_Palindrome(string input)
    {
        var result = IsPalindrome.Execute(input);

        Assert.True(result);
    }

    [Theory]
    [InlineData("hello")]
    [InlineData("Madam")]
    [InlineData("abc")]
    [InlineData("ab")]
    public void Returns_False_For_Non_Palindrome(string input)
    {
        var result = IsPalindrome.Execute(input);

        Assert.False(result);
    }

    [Fact]
    public void Includes_Spaces_And_Punctuation()
    {
        var result = IsPalindrome.Execute("ab ba");

        Assert.False(result);
    }
}