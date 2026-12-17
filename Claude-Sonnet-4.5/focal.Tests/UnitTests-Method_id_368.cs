using Xunit;

namespace focal.Tests
{
    public class Method_id_368Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestBothLengthsZeroReturnsMatrixWithZeros() { var result = Method_id_368.GenerateDistanceMatrix(0, 0); Assert.Equal(2, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(0, result[0, 0]); }
[Fact] internal void TestFirstLengthZeroSecondLengthPositive() { var result = Method_id_368.GenerateDistanceMatrix(0, 3); Assert.Equal(2, result.GetLength(0)); Assert.Equal(5, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[0, 1]); Assert.Equal(2, result[0, 2]); Assert.Equal(3, result[0, 3]); }
[Fact] internal void TestFirstLengthPositiveSecondLengthZero() { var result = Method_id_368.GenerateDistanceMatrix(3, 0); Assert.Equal(5, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[1, 0]); Assert.Equal(2, result[2, 0]); Assert.Equal(3, result[3, 0]); }
[Fact] internal void TestBothLengthsPositive() { var result = Method_id_368.GenerateDistanceMatrix(3, 4); Assert.Equal(5, result.GetLength(0)); Assert.Equal(6, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[1, 0]); Assert.Equal(2, result[2, 0]); Assert.Equal(3, result[3, 0]); Assert.Equal(1, result[0, 1]); Assert.Equal(2, result[0, 2]); Assert.Equal(3, result[0, 3]); Assert.Equal(4, result[0, 4]); }
[Fact] internal void TestFirstLengthOneSecondLengthOne() { var result = Method_id_368.GenerateDistanceMatrix(1, 1); Assert.Equal(3, result.GetLength(0)); Assert.Equal(3, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[1, 0]); Assert.Equal(1, result[0, 1]); }
[Fact] internal void TestLargerFirstLength() { var result = Method_id_368.GenerateDistanceMatrix(5, 2); Assert.Equal(7, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(5, result[5, 0]); Assert.Equal(2, result[0, 2]); }
[Fact] internal void TestLargerSecondLength() { var result = Method_id_368.GenerateDistanceMatrix(2, 5); Assert.Equal(4, result.GetLength(0)); Assert.Equal(7, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(2, result[2, 0]); Assert.Equal(5, result[0, 5]); }
[Fact] internal void TestMatrixDimensionsCorrect() { var result = Method_id_368.GenerateDistanceMatrix(10, 15); Assert.Equal(12, result.GetLength(0)); Assert.Equal(17, result.GetLength(1)); }
[Fact] internal void TestFirstRowInitialization() { var result = Method_id_368.GenerateDistanceMatrix(5, 5); for (int j = 0; j <= 5; j++) { Assert.Equal(j, result[0, j]); } }
[Fact] internal void TestFirstColumnInitialization() { var result = Method_id_368.GenerateDistanceMatrix(5, 5); for (int i = 0; i <= 5; i++) { Assert.Equal(i, result[i, 0]); } }

    }
}
