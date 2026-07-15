/*
 * ============================================================================
 * Exercise 031 - Tic Tac Toe Result
 *
 * Description
 * ----------------------------------------------------------------------------
 * Determine the winner of a Tic-Tac-Toe game.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Grid is always 3x3.
 * - Every cell contains either 'X' or 'O'.
 * - Return:
 *      GameResult.XWins
 *      GameResult.OWins
 *      GameResult.Draw
 *
 * A player wins when three identical symbols appear in:
 *  - any row
 *  - any column
 *  - either diagonal
 *
 * Example
 * ----------------------------------------------------------------------------
 *
 * X X X
 * O O X
 * O X O
 *
 * => XWins
 * ============================================================================
 */

public static class TicTacToeResult
{
    public static GameResult GetTicTacToeResult(char[,] grid)
    {
        throw new NotImplementedException();
    }
}

public enum GameResult
{
    Draw,
    XWins,
    OWins
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 031");
    }
}