/*
 * ============================================================================
 * Exercise 057 - Process Tasks Using Queue
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a simple task queue using Queue<T>.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement TaskQueue.
 *
 * - QueueTask(string task)
 *      - Add the task to the queue.
 *
 * - RunTask()
 *      - If there are no tasks:
 *          Print:
 *              "No tasks to run."
 *
 *      - Otherwise:
 *          Remove the first task from the queue.
 *          Print:
 *              "Processing: {taskName}"
 *
 *      - If the queue becomes empty after processing:
 *          Also print:
 *              "All tasks completed."
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * QueueTask("Build");
 * QueueTask("Test");
 *
 * RunTask();
 * =>
 * Processing: Build
 *
 * RunTask();
 * =>
 * Processing: Test
 * All tasks completed.
 *
 * RunTask();
 * =>
 * No tasks to run.
 * ============================================================================
 */

using System;
using System.Collections.Generic;

public class TaskQueue
{
    private readonly Queue<string> _tasks = new();

    public void QueueTask(string task)
    {
        throw new NotImplementedException();
    }

    public void RunTask()
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 057");
    }
}