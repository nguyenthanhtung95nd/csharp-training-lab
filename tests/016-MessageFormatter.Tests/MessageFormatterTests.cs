using Xunit;

public class MessageFormatterTests
{
    [Fact]
    public void ShoutFormatter_Should_Format_Message()
    {
        IMessageFormatter formatter = new ShoutFormatter();

        var result = formatter.Format("   Hello   ");

        Assert.Equal("SHOUT: HELLO!!!", result);
    }

    [Fact]
    public void WhisperFormatter_Should_Format_Message()
    {
        IMessageFormatter formatter = new WhisperFormatter();

        var result = formatter.Format("   Hello   ");

        Assert.Equal("whisper: (hello)", result);
    }

    [Theory]
    [InlineData("  ChatGPT ", "SHOUT: CHATGPT!!!")]
    [InlineData(" CSharp ", "SHOUT: CSHARP!!!")]
    public void ShoutFormatter_Should_Trim_And_Uppercase(
        string input,
        string expected)
    {
        IMessageFormatter formatter = new ShoutFormatter();

        Assert.Equal(expected, formatter.Format(input));
    }

    [Theory]
    [InlineData("  ChatGPT ", "whisper: (chatgpt)")]
    [InlineData(" CSharp ", "whisper: (csharp)")]
    public void WhisperFormatter_Should_Trim_And_Lowercase(
        string input,
        string expected)
    {
        IMessageFormatter formatter = new WhisperFormatter();

        Assert.Equal(expected, formatter.Format(input));
    }
}