using FluentAssertions;

namespace _070_MethodHidingLogger.Tests;

public class AdvancedLoggerTests
{
    [Fact]
    public void Logger_Should_Write_Default_Message()
    {
        using var writer = new StringWriter();
        Console.SetOut(writer);

        var logger = new Logger();

        logger.Log("Hello");

        writer.ToString()
            .Should()
            .Contain("[Default] Hello");
    }

    [Fact]
    public void AdvancedLogger_Log_Should_Default_To_Info()
    {
        using var writer = new StringWriter();
        Console.SetOut(writer);

        var logger = new AdvancedLogger();

        logger.Log("Application started");

        writer.ToString()
            .Should()
            .Contain("[Info] Application started");
    }

    [Fact]
    public void AdvancedLogger_Should_Log_Warning()
    {
        using var writer = new StringWriter();
        Console.SetOut(writer);

        var logger = new AdvancedLogger();

        logger.Log("Disk almost full", LogLevel.Warning);

        writer.ToString()
            .Should()
            .Contain("[Warning] Disk almost full");
    }

    [Fact]
    public void AdvancedLogger_Should_Log_Error()
    {
        using var writer = new StringWriter();
        Console.SetOut(writer);

        var logger = new AdvancedLogger();

        logger.Log("Unexpected error", LogLevel.Error);

        writer.ToString()
            .Should()
            .Contain("[Error] Unexpected error");
    }

    [Fact]
    public void Base_Reference_Should_Call_Base_Method()
    {
        using var writer = new StringWriter();
        Console.SetOut(writer);

        Logger logger = new AdvancedLogger();

        logger.Log("Hello");

        writer.ToString()
            .Should()
            .Contain("[Default] Hello");
    }
}