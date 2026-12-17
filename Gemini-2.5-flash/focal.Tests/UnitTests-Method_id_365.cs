using Xunit;

namespace focal.Tests
{
    public class Method_id_365Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void InitializeDistanceArrayStandardSizesReturnsCorrectMatrix() { int leftSize = 3; int rightSize = 4; int[,] resultMatrix = Method_id_365.InitializeDistanceArray(leftSize, rightSize); Assert.NotNull(resultMatrix); Assert.Equal(leftSize + 1, resultMatrix.GetLength(0)); Assert.Equal(rightSize + 1, resultMatrix.GetLength(1)); for (int i = 0; i <= leftSize; i++) { Assert.Equal(i, resultMatrix[i, 0]); } for (int j = 0; j <= rightSize; j++) { Assert.Equal(j, resultMatrix[0, j]); } for (int i = 1; i <= leftSize; i++) { for (int j = 1; j <= rightSize; j++) { Assert.Equal(0, resultMatrix[i, j]); } } }
[Fact] public void InitializeDistanceArrayLeftSizeZeroReturnsCorrectMatrix() { int leftSize = 0; int rightSize = 5; int[,] resultMatrix = Method_id_365.InitializeDistanceArray(leftSize, rightSize); Assert.NotNull(resultMatrix); Assert.Equal(leftSize + 1, resultMatrix.GetLength(0)); Assert.Equal(rightSize + 1, resultMatrix.GetLength(1)); Assert.Equal(0, resultMatrix[0, 0]); for (int j = 0; j <= rightSize; j++) { Assert.Equal(j, resultMatrix[0, j]); } }
[Fact] public void InitializeDistanceArrayRightSizeZeroReturnsCorrectMatrix() { int leftSize = 5; int rightSize = 0; int[,] resultMatrix = Method_id_365.InitializeDistanceArray(leftSize, rightSize); Assert.NotNull(resultMatrix); Assert.Equal(leftSize + 1, resultMatrix.GetLength(0)); Assert.Equal(rightSize + 1, resultMatrix.GetLength(1)); for (int i = 0; i <= leftSize; i++) { Assert.Equal(i, resultMatrix[i, 0]); } Assert.Equal(0, resultMatrix[0, 0]); }
[Fact] public void InitializeDistanceArrayBothSizesZeroReturnsCorrectMatrix() { int leftSize = 0; int rightSize = 0; int[,] resultMatrix = Method_id_365.InitializeDistanceArray(leftSize, rightSize); Assert.NotNull(resultMatrix); Assert.Equal(leftSize + 1, resultMatrix.GetLength(0)); Assert.Equal(rightSize + 1, resultMatrix.GetLength(1)); Assert.Equal(0, resultMatrix[0, 0]); }

    }
}
