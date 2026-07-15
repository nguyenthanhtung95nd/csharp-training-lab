using Xunit;

public class PathAnalyzerTests
{
    [Fact]
    public void AnalyzeFilePath_ShouldReturnCorrectInfo()
    {
        var segments = new[]
        {
            "Users",
            "Alice",
            "Documents",
            "report.pdf"
        };

        var result = PathAnalyzer.AnalyzeFilePath(segments);

        Assert.Equal("/Users/Alice/Documents/report.pdf", result.FullPath);
        Assert.Equal("report.pdf", result.FileName);
        Assert.Equal("pdf", result.Extension);
        Assert.Equal("/Users/Alice/Documents", result.Directory);
    }

    [Fact]
    public void AnalyzeFilePath_FileWithoutExtension()
    {
        var result = PathAnalyzer.AnalyzeFilePath(
            new[] { "tmp", "readme" });

        Assert.Equal("/tmp/readme", result.FullPath);
        Assert.Equal("readme", result.FileName);
        Assert.Equal("", result.Extension);
        Assert.Equal("/tmp", result.Directory);
    }

    [Fact]
    public void AnalyzeFilePath_MultipleDots()
    {
        var result = PathAnalyzer.AnalyzeFilePath(
            new[] { "backup", "archive.tar.gz" });

        Assert.Equal("archive.tar.gz", result.FileName);
        Assert.Equal("gz", result.Extension);
        Assert.Equal("/backup", result.Directory);
    }

    [Fact]
    public void AnalyzeFilePath_RootFile()
    {
        var result = PathAnalyzer.AnalyzeFilePath(
            new[] { "notes.txt" });

        Assert.Equal("/notes.txt", result.FullPath);
        Assert.Equal("/", result.Directory);
        Assert.Equal("txt", result.Extension);
    }

    [Fact]
    public void AnalyzeFilePath_Null_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(() =>
            PathAnalyzer.AnalyzeFilePath(null!));
    }

    [Fact]
    public void AnalyzeFilePath_HiddenFile()
    {
        var result = PathAnalyzer.AnalyzeFilePath(
            new[] { ".gitignore" });

        Assert.Equal(".gitignore", result.FileName);
        Assert.Equal("gitignore", result.Extension);
        Assert.Equal("/", result.Directory);
    }

    [Fact]
    public void AnalyzeFilePath_DeepDirectory()
    {
        var result = PathAnalyzer.AnalyzeFilePath(
            new[]
            {
                "A",
                "B",
                "C",
                "D",
                "file.txt"
            });

        Assert.Equal("/A/B/C/D/file.txt", result.FullPath);
        Assert.Equal("/A/B/C/D", result.Directory);
    }
}