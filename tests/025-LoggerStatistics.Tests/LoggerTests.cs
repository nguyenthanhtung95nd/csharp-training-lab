using Xunit;

public class LoggerTests
{
    [Fact]
    public void First_Log_Should_Have_Id_1()
    {
        var result = Logger.Log("Hello");

        Assert.Equal("[1] Hello", result);
    }

    [Fact]
    public void Counter_Should_Increment()
    {
        Logger.Log("One");

        var result = Logger.Log("Two");

        Assert.Equal("[3] Two", result);
    }

    [Fact]
    public void Log_Returns_Message_With_Id()
    {
        var result = Logger.Log("Testing");

        Assert.Contains("Testing", result);
        Assert.StartsWith("[", result);
    }
}