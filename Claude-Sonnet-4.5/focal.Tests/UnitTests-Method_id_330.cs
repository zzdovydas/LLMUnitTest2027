using Xunit;

namespace focal.Tests
{
    public class Method_id_330Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestValidSquareSymmetricMatrixWithConnections() { float[,] adjacencyMatrix = new float[,] { { 0, 1, 2 }, { 1, 0, 3 }, { 2, 3, 0 } }; Method_id_330.ValidateMatrix(adjacencyMatrix); }
[Fact] internal void TestNonSquareMatrixThrowsArgumentException() { float[,] adjacencyMatrix = new float[,] { { 0, 1 }, { 1, 0 }, { 2, 3 } }; var exception = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(adjacencyMatrix)); Assert.Equal("Adjacency matrix must be square!", exception.Message); }
[Fact] internal void TestNonSymmetricMatrixThrowsArgumentException() { float[,] adjacencyMatrix = new float[,] { { 0, 1, 2 }, { 3, 0, 4 }, { 2, 4, 0 } }; var exception = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(adjacencyMatrix)); Assert.Equal("Adjacency matrix must be symmetric!", exception.Message); }
[Fact] internal void TestDisconnectedGraphThrowsArgumentException() { float[,] adjacencyMatrix = new float[,] { { float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity }, { float.PositiveInfinity, 0, 1 }, { float.PositiveInfinity, 1, 0 } }; var exception = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(adjacencyMatrix)); Assert.Equal("Graph must be connected!", exception.Message); }
[Fact] internal void TestSingleNodeMatrixWithFiniteValue() { float[,] adjacencyMatrix = new float[,] { { 0 } }; Method_id_330.ValidateMatrix(adjacencyMatrix); }
[Fact] internal void TestSingleNodeMatrixWithInfiniteValueThrowsArgumentException() { float[,] adjacencyMatrix = new float[,] { { float.PositiveInfinity } }; var exception = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(adjacencyMatrix)); Assert.Equal("Graph must be connected!", exception.Message); }
[Fact] internal void TestSymmetryWithSmallDifferenceBelowThreshold() { float[,] adjacencyMatrix = new float[,] { { 0, 1.0f, 2.0f }, { 1.0000001f, 0, 3.0f }, { 2.0f, 3.0f, 0 } }; Method_id_330.ValidateMatrix(adjacencyMatrix); }
[Fact] internal void TestSymmetryWithDifferenceAboveThresholdThrowsArgumentException() { float[,] adjacencyMatrix = new float[,] { { 0, 1.0f, 2.0f }, { 1.01f, 0, 3.0f }, { 2.0f, 3.0f, 0 } }; var exception = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(adjacencyMatrix)); Assert.Equal("Adjacency matrix must be symmetric!", exception.Message); }
[Fact] internal void TestMatrixWithNaNValuesConnected() { float[,] adjacencyMatrix = new float[,] { { 0, float.NaN, 2 }, { float.NaN, 0, 3 }, { 2, 3, 0 } }; Method_id_330.ValidateMatrix(adjacencyMatrix); }
[Fact] internal void TestMatrixWithAllInfiniteValuesInRowThrowsArgumentException() { float[,] adjacencyMatrix = new float[,] { { float.PositiveInfinity, float.PositiveInfinity }, { float.PositiveInfinity, float.PositiveInfinity } }; var exception = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(adjacencyMatrix)); Assert.Equal("Graph must be connected!", exception.Message); }
[Fact] internal void TestTwoByTwoMatrixValid() { float[,] adjacencyMatrix = new float[,] { { 0, 5 }, { 5, 0 } }; Method_id_330.ValidateMatrix(adjacencyMatrix); }
[Fact] internal void TestLargerMatrixWithValidConnections() { float[,] adjacencyMatrix = new float[,] { { 0, 1, 2, 3 }, { 1, 0, 4, 5 }, { 2, 4, 0, 6 }, { 3, 5, 6, 0 } }; Method_id_330.ValidateMatrix(adjacencyMatrix); }

    }
}
