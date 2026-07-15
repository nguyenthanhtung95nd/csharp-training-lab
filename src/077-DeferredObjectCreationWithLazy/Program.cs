/*
 * ============================================================================
 * Exercise 077 - Implement Deferred Object Creation using Lazy<T>
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement the ReportManager class using Lazy<T> so that a Report object
 * is created only when it is accessed for the first time.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * - ReportManager contains a private Lazy<Report> field.
 * - The constructor accepts the report name.
 * - Initialize Lazy<Report> inside the constructor.
 * - The Report object should NOT be created until first accessed.
 * - Expose a Report property returning the created Report instance.
 * - Once created, the same Report instance should always be returned.
 *
 * Notes
 * ----------------------------------------------------------------------------
 * The Report class contains a static Created property used only by tests.
 * The constructor sets Created = true.
 *
 * Example
 * ----------------------------------------------------------------------------
 *
 * var manager = new ReportManager("Annual Report");
 *
 * Report.Created == false
 *
 * var report = manager.Report;
 *
 * Report.Created == true
 * report.Name == "Annual Report"
 * ============================================================================
 */

using System;

public class ReportManager
{
    private readonly Lazy<Report> _lazyReport;

    public ReportManager(string reportName)
    {
        throw new NotImplementedException();
    }

    public Report Report
    {
        get
        {
            throw new NotImplementedException();
        }
    }
}

public class Report
{
    // Used by unit tests
    public static bool Created { get; private set; } = false;

    public string Name { get; }

    public Report(string name)
    {
        Name = name;
        Created = true;
    }

    public static void Reset()
    {
        Created = false;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 077");
    }
}