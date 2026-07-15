/*
 * ============================================================================
 * Exercise 073 - Analyze a File Path
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement AnalyzeFilePath() which analyzes an array of path segments
 * (folders + filename) and returns a FilePathInfo record.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Input:
 *      string[] segments
 *
 * Return:
 *      FilePathInfo
 *
 * Properties:
 *      FullPath
 *      FileName
 *      Extension
 *      Directory
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Build an absolute path beginning with '/'.
 * - The last segment is always the file name.
 * - Extension should not include '.'.
 * - If the file has no extension, return "".
 * - Directory should not include the filename.
 * - Throw ArgumentNullException if segments is null.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * Input:
 * ["Users","Alice","Documents","report.pdf"]
 *
 * =>
 * FullPath   = "/Users/Alice/Documents/report.pdf"
 * FileName   = "report.pdf"
 * Extension  = "pdf"
 * Directory  = "/Users/Alice/Documents"
 *
 * Input:
 * ["tmp","readme"]
 *
 * =>
 * FullPath   = "/tmp/readme"
 * FileName   = "readme"
 * Extension  = ""
 * Directory  = "/tmp"
 * ============================================================================
 */

using System;

public static class PathAnalyzer
{
    public static FilePathInfo AnalyzeFilePath(string[] segments)
    {
        if (segments is null)
        {
            throw new ArgumentNullException(nameof(segments));
        }

        throw new NotImplementedException();
    }
}

public record FilePathInfo(
    string FullPath,
    string FileName,
    string Extension,
    string Directory);

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 073");
    }
}