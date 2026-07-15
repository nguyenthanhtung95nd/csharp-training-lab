/*
 * ============================================================================
 * Exercise 080 - Divide Integers into Equal-Sized Chunks
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement GetFullChunks() that divides an array of integers into
 * equal-sized chunks.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Input:
 *      int[] input
 *      int chunkSize
 *
 * Return:
 *      List<int[]>
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Split the array into chunks of exactly chunkSize elements.
 * - Ignore the final chunk if it contains fewer than chunkSize elements.
 * - If chunkSize is larger than the input length, return an empty list.
 * - Preserve the original ordering.
 *
 * Validation
 * ----------------------------------------------------------------------------
 * - Throw ArgumentNullException if input is null.
 * - Throw ArgumentException if chunkSize <= 0.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * input = [1,2,3,4,5,6]
 * chunkSize = 2
 *
 * =>
 * [1,2]
 * [3,4]
 * [5,6]
 *
 * input = [1,2,3,4,5]
 * chunkSize = 2
 *
 * =>
 * [1,2]
 * [3,4]
 *
 * input = [1,2]
 * chunkSize = 5
 *
 * =>
 * []
 * ============================================================================
 */

using System;
using System.Collections.Generic;

public static class ChunkUtils
{
    public static List<int[]> GetFullChunks(
        int[] input,
        int chunkSize)
    {
        if (input is null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        if (chunkSize <= 0)
        {
            throw new ArgumentException(
                "Chunk size must be greater than zero.",
                nameof(chunkSize));
        }

        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 080");
    }
}