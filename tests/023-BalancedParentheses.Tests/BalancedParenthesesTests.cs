using Xunit;

public class BalancedParenthesesTests
{
    [Theory]
    [InlineData("(a+b)", true)]
    [InlineData("((a+b))", true)]
    [InlineData("()", true)]
    [InlineData("", true)]
    [InlineData("abc", true)]
    [InlineData("(()", false)]
    [InlineData("())", false)]
    [InlineData(")(", false)]
    [InlineData("((()))", true)]
    [InlineData("((())", false)]
    public void Returns_Expected_Result(
        string input,
        bool expected)
    {
        var result =
            BalancedParentheses.AreParenthesesBalanced(input);

        Assert.Equal(expected, result);
    }
}