/*
 * ============================================================================
 * Exercise 098 - Group Anagrams
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement the static method GroupAnagrams().
 *
 * Given a list of lowercase words, return a list of groups where each group
 * contains words that are anagrams of one another.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement:
 *
 *      GroupAnagrams(List<string> words)
 *
 * - If words is null, throw ArgumentNullException.
 *   (already implemented)
 *
 * - If words is empty, return an empty list.
 *   (already implemented)
 *
 * - All words are lowercase, non-null and non-empty.
 *
 * - Duplicate words should remain in the same group.
 *
 * - The order of groups is NOT important.
 *
 * - The order of words inside each group is NOT important.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * Input:
 * ["eat","tea","tan","ate","nat","bat"]
 *
 * Output:
 *
 * [
 *   ["eat","tea","ate"],
 *   ["tan","nat"],
 *   ["bat"]
 * ]
 *
 * Input:
 * ["abc","cab","abc"]
 *
 * Output:
 *
 * [
 *   ["abc","cab","abc"]
 * ]
 * ============================================================================
 */

using System;
using System.Collections.Generic;

public static class AnagramGrouper
{
    public static List<List<string>> GroupAnagrams(List<string> words)
    {
        if (words is null)
        {
            throw new ArgumentNullException(nameof(words));
        }

        if (words.Count == 0)
        {
            return new List<List<string>>();
        }

        // your code goes here
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 098");
    }
}