using Xunit;

namespace focal.Tests
{
    public class Method_id_368Tests
    {
        // Generated tests will be inserted below.
        class MethodId368Tests
{
    [Fact]
    void TestPositiveLengthsInitializeMatrix()
    {
        int firstLength = 3;
        int secondLength = 4;

        int[,] matrix = Method_id_368.GenerateDistanceMatrix(firstLength, secondLength);

        Assert.Equal(5, matrix.GetLength(0));
        Assert.Equal(6, matrix.GetLength(1));
        Assert.Equal(0, matrix[0, 0]);
        Assert.Equal(1, matrix[1, 0]);
        Assert.Equal(2, matrix[2, 0]);
        Assert.Equal(3, matrix[3, 0]);
        Assert.Equal(0, matrix[4, 0]);
        Assert.Equal(0, matrix[0, 0]);
        Assert.Equal(1, matrix[0, 1]);
        Assert.Equal(2, matrix[0, 2]);
        Assert.Equal(3, matrix[0, 3]);
        Assert.Equal(4, matrix[0, 4]);
        Assert.Equal(0, matrix[0, 5]);
        Assert.Equal(0, matrix[1, 1]);
        Assert.Equal(0, matrix[2, 3]);
        Assert.Equal(0, matrix[3, 4]);
        Assert.Equal(0, matrix[4, 5]);
    }

    [Fact]
    void TestZeroLengthsCreateMinimumMatrix()
    {
        int firstLength = 0;
        int secondLength = 0;

        int[,] matrix = Method_id_368.GenerateDistanceMatrix(firstLength, secondLength);

        Assert.Equal(2, matrix.GetLength(0));
        Assert.Equal(2, matrix.GetLength(1));
        Assert.Equal(0, matrix[0, 0]);
        Assert.Equal(0, matrix[0, 1]);
        Assert.Equal(0, matrix[1, 0]);
        Assert.Equal(0, matrix[1, 1]);
    }

    [Fact]
    void TestNegativeOneFirstLengthSkipsFirstLoop()
    {
        int firstLength = -1;
        int secondLength = 2;

        int[,] matrix = Method_id_368.GenerateDistanceMatrix(firstLength, secondLength);

        Assert.Equal(1, matrix.GetLength(0));
        Assert.Equal(4, matrix.GetLength(1));
        Assert.Equal(0, matrix[0, 0]);
        Assert.Equal(1, matrix[0, 1]);
        Assert.Equal(2, matrix[0, 2]);
        Assert.Equal(0, matrix[0, 3]);
    }

    [Fact]
    void TestNegativeOneSecondLengthSkipsSecondLoop()
    {
        int firstLength = 2;
        int secondLength = -1;

        int[,] matrix = Method_id_368.GenerateDistanceMatrix(firstLength, secondLength);

        Assert.Equal(4, matrix.GetLength(0));
        Assert.Equal(1, matrix.GetLength(1));
        Assert.Equal(0, matrix[0, 0]);
        Assert.Equal(1, matrix[1, 0]);
        Assert.Equal(2, matrix[2, 0]);
        Assert.Equal(0, matrix[3, 0]);
    }

    [Fact]
    void TestNegativeOneLengthsSkipBothLoops()
    {
        int firstLength = -1;
        int secondLength = -1;

        int[,] matrix = Method_id_368.GenerateDistanceMatrix(firstLength, secondLength);

        Assert.Equal(1, matrix.GetLength(0));
        Assert.Equal(1, matrix.GetLength(1));
        Assert.Equal(0, matrix[0, 0]);
    }
}

    }
}
