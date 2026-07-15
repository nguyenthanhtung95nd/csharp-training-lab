/*
 * ============================================================================
 * Exercise 011 - Try Read File
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement TryReadFile using IFileSystem and ILogger.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Return the file contents when the file exists.
 * - If FileNotFoundException occurs:
 *      - Log a warning containing the exception message.
 *      - Rethrow the exception.
 * - Always log:
 *
 *      Attempted to read file: {fileName}
 *
 * ============================================================================
 */

public interface IFileSystem
{
    string ReadFile(string fileName);
}

public interface ILogger
{
    void LogInformation(string message);

    void LogWarning(string message);
}

public class FileReader
{
    public FileReader(IFileSystem fileSystem, ILogger logger)
    {
        throw new NotImplementedException();
    }

    public string TryReadFile(string fileName)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 011");
    }
}