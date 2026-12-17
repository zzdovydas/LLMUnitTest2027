using Xunit;

namespace focal.Tests
{
    public class Method_id_368Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroLengthsReturnsCorrectMatrix() { int firstLength = 0; int secondLength = 0; var result = Method_id_368.GenerateDistanceMatrix(firstLength, secondLength); Assert.Equal(2, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(0, result[0,0]); Assert.Equal(1, result[1,0]); Assert.Equal(1, result[0,1]); }
[Fact] public void TestNonZeroLengthsReturnsCorrectMatrix() { int firstLength = 2; int secondLength = 3; var result = Method_id_368.GenerateDistanceMatrix(firstLength, secondLength); Assert.Equal(4, result.GetLength(0)); Assert.Equal(5, result.GetLength(1)); for (int i = 0; i <= firstLength; i++) { Assert.Equal(i, result[i, 0]); } for (int j = 0; j <= secondLength; j++) { Assert.Equal(j, result[0, j]); } }
[Fact] public void TestMatrixIsInitializedBeyondInputLengths() { int firstLength = 1; int secondLength = 1; var result = Method_id_368.GenerateDistanceMatrix(firstLength, secondLength); Assert.Equal(0, result[2,2]); }

    }
}
