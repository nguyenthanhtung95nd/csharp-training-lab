/*
 * ============================================================================
 * Exercise 055 - Transform Numbers With Delegate
 *
 * Description
 * ----------------------------------------------------------------------------
 * Transform every number in a list using a delegate.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement TransformNumbers().
 *
 * - Input:
 *      List<float> input
 *      Func<float, float> transform
 *
 * - Return:
 *      A new List<float> where every element is the result of applying
 *      the transform delegate.
 *
 * - Do not modify the original list.
 *
 * - Consider using LINQ's Select().
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * input = [1, 2, 3]
 * transform = x => x * 2
 *
 * =>
 * [2, 4, 6]
 *
 * input = [4, 9, 16]
 * transform = x => MathF.Sqrt(x)
 *
 * =>
 * [2, 3, 4]
 * ============================================================================
 */

using System;
using System.Collections.Generic;

public static class NumberTransformer
{
    public static List<float> TransformNumbers(
        List<float> input,
        Func<float, float> transform)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 055");
    }
}