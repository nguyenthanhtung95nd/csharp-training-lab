using Xunit;

public class MatrixTests
{
    [Fact]
    public void Indexer_Can_Set_And_Get_Value()
    {
        var matrix = new Matrix(2, 2);

        matrix[0, 1] = 10;

        Assert.Equal(10, matrix[0, 1]);
    }

    [Fact]
    public void Can_Add_Two_Matrices()
    {
        var left = new Matrix(2, 2);
        var right = new Matrix(2, 2);

        left[0, 0] = 1;
        left[0, 1] = 2;
        left[1, 0] = 3;
        left[1, 1] = 4;

        right[0, 0] = 10;
        right[0, 1] = 20;
        right[1, 0] = 30;
        right[1, 1] = 40;

        var result = left + right;

        Assert.Equal(11, result[0, 0]);
        Assert.Equal(22, result[0, 1]);
        Assert.Equal(33, result[1, 0]);
        Assert.Equal(44, result[1, 1]);
    }

    [Fact]
    public void Throws_When_Dimensions_Do_Not_Match()
    {
        var left = new Matrix(2, 2);
        var right = new Matrix(3, 2);

        Assert.Throws<ArgumentException>(() =>
        {
            var result = left + right;
        });
    }
}