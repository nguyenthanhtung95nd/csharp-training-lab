/*
 * ============================================================================
 * Exercise 056 - Define Custom Attribute
 *
 * Description
 * ----------------------------------------------------------------------------
 * Define a custom attribute that specifies the maximum allowed length
 * for a string property.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement MaxLengthAttribute.
 *
 * - The attribute must:
 *      - Inherit from Attribute.
 *      - Be applicable to properties only.
 *      - Expose an integer property named Length.
 *      - Have a constructor accepting an integer length.
 *      - Throw ArgumentOutOfRangeException when length <= 0.
 *
 * - This exercise only defines the attribute.
 *   No validation logic is required.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * public class User
 * {
 *     [MaxLength(50)]
 *     public string Name { get; set; }
 * }
 * ============================================================================
 */

using System;

[AttributeUsage(AttributeTargets.Property)]
public sealed class MaxLengthAttribute : Attribute
{
    public int Length { get; }

    public MaxLengthAttribute(int length)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 056");
    }
}