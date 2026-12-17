using Xunit;

namespace focal.Tests
{
    public class Method_id_368Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroLengthsReturnsMatrixOfSizeTwoByTwo() { int[,] result = Method_id_368.GenerateDistanceMatrix(0, 0); Assert.Equal(2, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(0, result[0, 1]); Assert.Equal(0, result[1, 0]); Assert.Equal(0, result[1, 1]); }
[Fact] public void TestMatrixDimensionsAreLengthsPlusTwo() { int[,] result = Method_id_368.GenerateDistanceMatrix(3, 5); Assert.Equal(5, result.GetLength(0)); Assert.Equal(7, result.GetLength(1)); }
[Fact] public void TestFirstColumnIsInitializedWithIndices() { int[,] result = Method_id_368.GenerateDistanceMatrix(4, 2); for (int i = 0; i <= 4; i++) { Assert.Equal(i, result[i, 0]); } }
[Fact] public void TestFirstRowIsInitializedWithIndices() { int[,] result = Method_id_368.GenerateDistanceMatrix(2, 4); for (int j = 0; j <= 4; j++) { Assert.Equal(j, result[0, j]); } }
[Fact] public void TestRemainingCellsAreZero() { int[,] result = Method_id_368.GenerateDistanceMatrix(3, 3); for (int i = 1; i < result.GetLength(0); i++) { for (int j = 1; j < result.GetLength(1); j++) { Assert.Equal(0, result[i, j]); } } }
[Fact] public void TestExtraLastRowAndColumnAreZeroExceptFirstIndex() { int[,] result = Method_id_368.GenerateDistanceMatrix(2, 3); Assert.Equal(0, result[3, 0]); Assert.Equal(0, result[0, 4]); Assert.Equal(0, result[3, 4]); }
[Fact] public void TestFirstLengthZeroSecondPositive() { int[,] result = Method_id_368.GenerateDistanceMatrix(0, 3); Assert.Equal(2, result.GetLength(0)); Assert.Equal(5, result.GetLength(1)); for (int j = 0; j <= 3; j++) { Assert.Equal(j, result[0, j]); } Assert.Equal(0, result[1, 0]); }
[Fact] public void TestSecondLengthZeroFirstPositive() { int[,] result = Method_id_368.GenerateDistanceMatrix(3, 0); Assert.Equal(5, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); for (int i = 0; i <= 3; i++) { Assert.Equal(i, result[i, 0]); } Assert.Equal(0, result[0, 1]); }
[Fact] public void TestNegativeFirstLengthThrowsOverflowException() { Assert.Throws<OverflowException>(() => Method_id_368.GenerateDistanceMatrix(-3, 2)); }
[Fact] public void TestNegativeSecondLengthThrowsOverflowException() { Assert.Throws<OverflowException>(() => Method_id_368.GenerateDistanceMatrix(2, -3)); }

    }
}
