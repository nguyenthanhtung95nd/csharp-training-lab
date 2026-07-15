/*
 * ============================================================================
 * Exercise 083 - Square a List of Numbers in Parallel
 *
 * Description
 * ----------------------------------------------------------------------------
 * Square every integer in a list using Parallel.ForEach.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement SquareAll().
 *
 * - Input:
 *      List<int> numbers
 *
 * - Return:
 *      List<int>
 *
 * - Throw ArgumentNullException if numbers is null.
 *
 * - Use Parallel.ForEach to calculate each square.
 *
 * - The output list must preserve the same order as the input list.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * [1,2,3,4]
 *
 * =>
 *
 * [1,4,9,16]
 *
 * [-2,5]
 *
 * =>
 *
 * [4,25]
 *
 * []
 *
 * =>
 *
 * []
 * ============================================================================
 */

using System.Collections.Concurrent;

public static class ParallelMath
{
    public static List<int> SquareAll(List<int> numbers)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 083");
    }
}