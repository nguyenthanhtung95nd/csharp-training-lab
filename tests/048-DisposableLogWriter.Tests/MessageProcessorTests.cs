using Xunit;

public class MessageProcessorTests
{
    [Fact]
    public void Throws_When_Log_Name_Is_Null()
    {
        Assert.Throws<ArgumentException>(
            () => MessageProcessor.ProcessMessages(
                null!,
                Array.Empty<string>()));
    }

    [Fact]
    public void Throws_When_Log_Name_Is_Empty()
    {
        Assert.Throws<ArgumentException>(
            () => MessageProcessor.ProcessMessages(
                "",
                Array.Empty<string>()));
    }

    [Fact]
    public void Throws_When_Messages_Is_Null()
    {
        Assert.Throws<ArgumentNullException>(
            () => MessageProcessor.ProcessMessages(
                "AppLog",
                null!));
    }

    [Fact]
    public void Can_Process_Empty_Message_List()
    {
        MessageProcessor.ProcessMessages(
            "AppLog",
            Array.Empty<string>());
    }

    [Fact]
    public void Can_Process_Multiple_Messages()
    {
        MessageProcessor.ProcessMessages(
            "AppLog",
            new[]
            {
                "Start",
                "Processing",
                "Completed"
            });
    }

    [Fact]
    public void LogWriter_Is_Disposable()
    {
        Assert.True(
            typeof(IDisposable)
                .IsAssignableFrom(typeof(LogWriter)));
    }
}