/*
 * ============================================================================
 * Exercise 100 - Generate Wizard Name
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement the static method GenerateWizardName().
 *
 * The method receives:
 *
 *      List<string> names
 *      List<string> titles
 *      Random random
 *
 * It should randomly choose:
 *
 * - one wizard name
 * - one wizard title
 *
 * and return the full wizard name using the format:
 *
 *      "{Name} the {Title}"
 *
 * Example:
 *
 *      "Aldous the Shadow"
 *
 * A Random instance is supplied as a parameter to make the method testable.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement:
 *
 *      GenerateWizardName(
 *          List<string> names,
 *          List<string> titles,
 *          Random random)
 *
 * Validation is already implemented by ValidateInput().
 *
 * You may assume:
 *
 * - names contains at least one item
 * - titles contains at least one item
 * - random is valid
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * names:
 * ["Magnus", "Seraphina", "Aldous"]
 *
 * titles:
 * ["Wise", "Shadow", "Arcane"]
 *
 * Possible outputs:
 *
 * "Magnus the Wise"
 * "Aldous the Shadow"
 * "Seraphina the Arcane"
 * ============================================================================
 */

using System;
using System.Collections.Generic;

public static class WizardNameGenerator
{
    public static string GenerateWizardName(
        List<string> names,
        List<string> titles,
        Random random)
    {
        ValidateInput(names, titles, random);

        // your code goes here
        throw new NotImplementedException();
    }

    private static void ValidateInput(
        List<string> names,
        List<string> titles,
        Random random)
    {
        if (names is null)
            throw new ArgumentNullException(nameof(names));

        if (titles is null)
            throw new ArgumentNullException(nameof(titles));

        if (random is null)
            throw new ArgumentNullException(nameof(random));

        if (names.Count == 0)
            throw new ArgumentException("Names list cannot be empty.", nameof(names));

        if (titles.Count == 0)
            throw new ArgumentException("Titles list cannot be empty.", nameof(titles));
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 100");
    }
}