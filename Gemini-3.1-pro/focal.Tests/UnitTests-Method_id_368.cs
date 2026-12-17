using Xunit;

namespace focal.Tests
{
    public class Method_id_368Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(0, 0, 2, 2)] [InlineData(1, 0, 3, 2)] [InlineData(0, 1, 2, 3)] [InlineData(5, 5, 7, 7)] public void GenerateDistanceMatrixReturnsMatrixOfCorrectDimensions(int firstLength, int secondLength, int expectedRows, int expectedCols) { var result = Method_id_368.GenerateDistanceMatrix(firstLength, secondLength); Assert.Equal(expectedRows, result.GetLength(0)); Assert.Equal(expectedCols, result.GetLength(1)); }
[Fact] public void GenerateDistanceMatrixInitializesRowsAndColumnsCorrectly() { int firstLength = 2; int secondLength = 3; var result = Method_id_368.GenerateDistanceMatrix(firstLength, secondLength); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[1, 0]); Assert.Equal(2, result[2, 0]); Assert.Equal(1, result[0, 1]); Assert.Equal(2, result[0, 2]); Assert.Equal(3, result[0, 3]); Assert.Equal(0, result[1, 1]); Assert.Equal(0, result[2, 3]); }

    }
}
