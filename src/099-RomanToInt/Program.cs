/*
 * ============================================================================
 * Exercise 099 - Roman To Integer
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement the static method RomanToInt that converts a Roman numeral into
 * its integer value.
 *
 * Roman numerals use the following symbols:
 *
 *      I = 1
 *      V = 5
 *      X = 10
 *      L = 50
 *      C = 100
 *      D = 500
 *      M = 1000
 *
 * Rules
 * ----------------------------------------------------------------------------
 * Symbols are normally added from left to right.
 *
 * Examples:
 *
 *      VI  = 6
 *      XII = 12
 *
 * If a smaller value appears before a larger value, subtract it instead.
 *
 * Examples:
 *
 *      IV = 4
 *      IX = 9
 *      XL = 40
 *      XC = 90
 *      CD = 400
 *      CM = 900
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement:
 *
 *      RomanToInt(string roman)
 *
 * - Throw ArgumentNullException if roman is null.
 *   (already implemented)
 *
 * - Throw ArgumentException if:
 *      - the string is empty
 *      - contains only whitespace
 *      - contains lowercase characters
 *   (already implemented)
 *
 * - You may assume every remaining Roman numeral is valid.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * RomanToInt("III")
 * =>
 * 3
 *
 * RomanToInt("LVIII")
 * =>
 * 58
 *
 * RomanToInt("MCMXCIV")
 * =>
 * 1994
 *
 * RomanToInt("MMMCMXCIX")
 * =>
 * 3999
 * ============================================================================
 */

using System;
using System.Collections.Generic;

public static class RomanConverter
{
    private static readonly Dictionary<char, int> RomanMap = new()
    {
        { 'I', 1 },
        { 'V', 5 },
        { 'X', 10 },
        { 'L', 50 },
        { 'C', 100 },
        { 'D', 500 },
        { 'M', 1000 }
    };

    public static int RomanToInt(string roman)
    {
        if (roman is null)
        {
            throw new ArgumentNullException(nameof(roman));
        }

        if (string.IsNullOrWhiteSpace(roman) ||
            roman != roman.ToUpperInvariant())
        {
            throw new ArgumentException(
                "Roman numeral must be uppercase and non-empty.",
                nameof(roman));
        }

        // your code goes here
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 099");
    }
}