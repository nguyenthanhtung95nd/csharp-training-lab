using Xunit;

public class TicTacToeResultTests
{
    [Fact]
    public void Returns_XWins_For_Row()
    {
        char[,] grid =
        {
            { 'X','X','X' },
            { 'O','O','X' },
            { 'O','X','O' }
        };

        var result =
            TicTacToeResult.GetTicTacToeResult(grid);

        Assert.Equal(GameResult.XWins, result);
    }

    [Fact]
    public void Returns_OWins_For_Column()
    {
        char[,] grid =
        {
            { 'O','X','X' },
            { 'O','X','X' },
            { 'O','X','O' }
        };

        var result =
            TicTacToeResult.GetTicTacToeResult(grid);

        Assert.Equal(GameResult.OWins, result);
    }

    [Fact]
    public void Returns_XWins_For_Main_Diagonal()
    {
        char[,] grid =
        {
            { 'X','O','O' },
            { 'O','X','O' },
            { 'O','O','X' }
        };

        var result =
            TicTacToeResult.GetTicTacToeResult(grid);

        Assert.Equal(GameResult.XWins, result);
    }

    [Fact]
    public void Returns_OWins_For_Anti_Diagonal()
    {
        char[,] grid =
        {
            { 'X','X','O' },
            { 'X','O','X' },
            { 'O','X','X' }
        };

        var result =
            TicTacToeResult.GetTicTacToeResult(grid);

        Assert.Equal(GameResult.OWins, result);
    }

    [Fact]
    public void Returns_Draw()
    {
        char[,] grid =
        {
            { 'X','O','X' },
            { 'O','X','O' },
            { 'O','X','O' }
        };

        var result =
            TicTacToeResult.GetTicTacToeResult(grid);

        Assert.Equal(GameResult.Draw, result);
    }
}