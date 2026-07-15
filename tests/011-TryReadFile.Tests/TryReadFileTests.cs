using Xunit;

public class TryReadFileTests
{
    [Fact]
    public void Returns_File_Content_When_File_Exists()
    {
        var fileSystem = new FakeFileSystem("Hello World");
        var logger = new FakeLogger();

        var reader = new FileReader(fileSystem, logger);

        var result = reader.TryReadFile("hello.txt");

        Assert.Equal("Hello World", result);

        Assert.Contains(
            "Attempted to read file: hello.txt",
            logger.InformationLogs);
    }

    [Fact]
    public void Logs_Warning_And_Rethrows_When_File_Not_Found()
    {
        var fileSystem = new ThrowingFileSystem();
        var logger = new FakeLogger();

        var reader = new FileReader(fileSystem, logger);

        Assert.Throws<FileNotFoundException>(
            () => reader.TryReadFile("missing.txt"));

        Assert.Single(logger.WarningLogs);

        Assert.Contains(
            "missing.txt",
            logger.WarningLogs[0]);

        Assert.Contains(
            "Attempted to read file: missing.txt",
            logger.InformationLogs);
    }
}

public class FakeFileSystem : IFileSystem
{
    private readonly string _content;

    public FakeFileSystem(string content)
    {
        _content = content;
    }

    public string ReadFile(string fileName)
    {
        return _content;
    }
}

public class ThrowingFileSystem : IFileSystem
{
    public string ReadFile(string fileName)
    {
        throw new FileNotFoundException($"File '{fileName}' was not found.");
    }
}

public class FakeLogger : ILogger
{
    public List<string> InformationLogs { get; } = new();

    public List<string> WarningLogs { get; } = new();

    public void LogInformation(string message)
    {
        InformationLogs.Add(message);
    }

    public void LogWarning(string message)
    {
        WarningLogs.Add(message);
    }
}