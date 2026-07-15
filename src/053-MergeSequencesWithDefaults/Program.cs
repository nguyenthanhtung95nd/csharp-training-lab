/*
 * ============================================================================
 * Exercise 053 - Merge Sequences With Default Values
 *
 * Description
 * ----------------------------------------------------------------------------
 * Merge two sequences into a list of key/value pairs.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement MergeNamesAndScores().
 *
 * - Input:
 *      List<string> names
 *      List<int> scores
 *
 * - Return:
 *      List<KeyValuePair<string, int>>
 *
 * - If one list is shorter than the other:
 *      - Missing names should use default(string) (null)
 *      - Missing scores should use default(int) (0)
 *
 * - The resulting list length should equal the longer input list.
 *
 * - Consider using the default keyword.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * names = ["John", "Alice"]
 * scores = [90, 80]
 *
 * =>
 * [("John",90),("Alice",80)]
 *
 * names = ["John"]
 * scores = [90,80]
 *
 * =>
 * [("John",90),(null,80)]
 *
 * names = ["John","Alice"]
 * scores = [90]
 *
 * =>
 * [("John",90),("Alice",0)]
 * ============================================================================
 */

public static class Merger
{
    public static List<KeyValuePair<string, int>> MergeNamesAndScores(
        List<string> names,
        List<int> scores)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 053");
    }
}