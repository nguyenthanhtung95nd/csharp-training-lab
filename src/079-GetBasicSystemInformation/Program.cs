/*
 * ============================================================================
 * Exercise 079 - Get Basic System Information
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement GetSystemInfo() that returns information about the current
 * operating system and process.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Return a SystemInfo record containing:
 *
 * - OperatingSystem (string)
 *      "Windows"
 *      "Linux"
 *      "macOS"
 *      otherwise "Unknown"
 *
 * - ProcessorCount (int)
 *      Environment.ProcessorCount
 *
 * - Is64BitProcess (bool)
 *      Environment.Is64BitProcess
 *
 * Hint
 * ----------------------------------------------------------------------------
 * Use RuntimeInformation.IsOSPlatform().
 *
 * Example
 * ----------------------------------------------------------------------------
 *
 * var info = SystemInspector.GetSystemInfo();
 *
 * info.OperatingSystem == "Windows"
 * info.ProcessorCount > 0
 * info.Is64BitProcess == true
 * ============================================================================
 */

using System;
using System.Runtime.InteropServices;

public static class SystemInspector
{
    public static SystemInfo GetSystemInfo()
    {
        throw new NotImplementedException();
    }
}

public record SystemInfo(
    string OperatingSystem,
    int ProcessorCount,
    bool Is64BitProcess);

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 079");
    }
}