/*
 * ============================================================================
 * Exercise 044 - Binary Search
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement the BinarySearch method to find the index of a target value in
 * a sorted integer array.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Throw ArgumentNullException if the array is null.
 * - The array is sorted in ascending order.
 * - Return the index of the target if found.
 * - Return -1 if the target does not exist.
 * - Do not use Array.BinarySearch().
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * numbers = [1, 3, 5, 7, 9]
 *
 * target = 5
 * => 2
 *
 * target = 1
 * => 0
 *
 * target = 9
 * => 4
 *
 * target = 4
 * => -1
 * ============================================================================
 */

using System;

public static class BinarySearchExercise
{
    public static int BinarySearch(
        int[] numbers,
        int target)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 044");
    }
}