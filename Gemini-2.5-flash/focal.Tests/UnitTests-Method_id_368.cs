using Xunit;

namespace focal.Tests
{
    public class Method_id_368Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GenerateDistanceMatrixReturnsCorrectDimensionsForZeroLengths() { int firstLength = 0; int secondLength = 0; int[,] result = Method_id_368.GenerateDistanceMatrix(firstLength, secondLength); Assert.NotNull(result); Assert.Equal(firstLength + 2, result.GetLength(0)); Assert.Equal(secondLength + 2, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(0, result[1, 0]); Assert.Equal(0, result[0, 1]); Assert.Equal(0, result[1, 1]); }
[Fact] public void GenerateDistanceMatrixReturnsCorrectDimensionsAndValuesForFirstLengthZero() { int firstLength = 0; int secondLength = 5; int[,] result = Method_id_368.GenerateDistanceMatrix(firstLength, secondLength); Assert.NotNull(result); Assert.Equal(firstLength + 2, result.GetLength(0)); Assert.Equal(secondLength + 2, result.GetLength(1)); Assert.Equal(0, result[0, 0]); for (int j = 0; j <= secondLength; j++) { Assert.Equal(j, result[0, j]); } for (int i = 1; i < result.GetLength(0); i++) { for (int j = 0; j < result.GetLength(1); j++) { if (i == 0 && j <= secondLength) { continue; } Assert.Equal(0, result[i, j]); } } }
[Fact] public void GenerateDistanceMatrixReturnsCorrectDimensionsAndValuesForSecondLengthZero() { int firstLength = 5; int secondLength = 0; int[,] result = Method_id_368.GenerateDistanceMatrix(firstLength, secondLength); Assert.NotNull(result); Assert.Equal(firstLength + 2, result.GetLength(0)); Assert.Equal(secondLength + 2, result.GetLength(1)); Assert.Equal(0, result[0, 0]); for (int i = 0; i <= firstLength; i++) { Assert.Equal(i, result[i, 0]); } for (int i = 0; i < result.GetLength(0); i++) { for (int j = 1; j < result.GetLength(1); j++) { if (j == 0 && i <= firstLength) { continue; } Assert.Equal(0, result[i, j]); } } }
[Fact] public void GenerateDistanceMatrixReturnsCorrectDimensionsAndValuesForPositiveLengths() { int firstLength = 3; int secondLength = 4; int[,] result = Method_id_368.GenerateDistanceMatrix(firstLength, secondLength); Assert.NotNull(result); Assert.Equal(firstLength + 2, result.GetLength(0)); Assert.Equal(secondLength + 2, result.GetLength(1)); Assert.Equal(0, result[0, 0]); for (int i = 0; i <= firstLength; i++) { Assert.Equal(i, result[i, 0]); } for (int j = 0; j <= secondLength; j++) { Assert.Equal(j, result[0, j]); } for (int i = 1; i < result.GetLength(0); i++) { for (int j = 1; j < result.GetLength(1); j++) { Assert.Equal(0, result[i, j]); } } }

    }
}
