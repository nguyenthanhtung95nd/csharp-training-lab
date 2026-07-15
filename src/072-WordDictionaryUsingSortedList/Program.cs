/*
 * ============================================================================
 * Exercise 072 - Create a Simple Dictionary Using SortedList
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a WordDictionary class using SortedList<string, string>.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement:
 *
 * - AddWord(string word, string definition)
 *      Adds a new word and its definition.
 *      If the word already exists, throw:
 *          ArgumentException("This word already exists.")
 *
 * - GetDefinition(string word)
 *      Returns the definition.
 *      If the word does not exist, throw:
 *          KeyNotFoundException
 *
 * - Count property
 *      Returns the number of words.
 *
 * Notes
 * ----------------------------------------------------------------------------
 * - Words are case-sensitive.
 * - SortedList automatically keeps keys sorted alphabetically.
 *
 * Example
 * ----------------------------------------------------------------------------
 *
 * AddWord("cat", "Animal")
 * AddWord("apple", "Fruit")
 *
 * Count => 2
 *
 * GetDefinition("cat")
 * => "Animal"
 *
 * AddWord("cat", "Another")
 * => throws ArgumentException
 *
 * GetDefinition("dog")
 * => throws KeyNotFoundException
 * ============================================================================
 */

using System;
using System.Collections.Generic;

public class WordDictionary
{
    // TODO: Use SortedList<string, string>

    public int Count
    {
        get
        {
            throw new NotImplementedException();
        }
    }

    public void AddWord(string word, string definition)
    {
        throw new NotImplementedException();
    }

    public string GetDefinition(string word)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 072");
    }
}