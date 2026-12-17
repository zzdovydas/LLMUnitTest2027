using Xunit;

namespace focal.Tests
{
    public class Method_id_330Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ValidateMatrixValidInputPasses() { float[,] adjacencyMatrix = { { 0f, 1f, 2f }, { 1f, 0f, 3f }, { 2f, 3f, 0f } }; Method_id_330.ValidateMatrix(adjacencyMatrix); }
[Fact] public void ValidateMatrixNonSquareThrowsArgumentException() { float[,] adjacencyMatrix = { { 0f, 1f }, { 1f, 0f }, { 2f, 3f } }; ArgumentException ex = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(adjacencyMatrix)); Assert.Equal("Adjacency matrix must be square!", ex.Message); }
[Fact] public void ValidateMatrixNonSymmetricThrowsArgumentException() { float[,] adjacencyMatrix = { { 0f, 1f }, { 2f, 0f } }; ArgumentException ex = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(adjacencyMatrix)); Assert.Equal("Adjacency matrix must be symmetric!", ex.Message); }
[Fact] public void ValidateMatrixDisconnectedGraphThrowsArgumentException() { float[,] adjacencyMatrix = { { 0f, 1f, float.PositiveInfinity }, { 1f, 0f, float.PositiveInfinity }, { float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity } }; ArgumentException ex = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(adjacencyMatrix)); Assert.Equal("Graph must be connected!", ex.Message); }
[Fact] public void ValidateMatrixSingleNodeGraphValid() { float[,] adjacencyMatrix = { { 0f } }; Method_id_330.ValidateMatrix(adjacencyMatrix); }
[Fact] public void ValidateMatrixEmptyMatrixValid() { float[,] adjacencyMatrix = new float[0, 0]; Method_id_330.ValidateMatrix(adjacencyMatrix); }
[Fact] public void ValidateMatrixSymmetricWithSmallDifferenceValid() { float[,] adjacencyMatrix = { { 0f, 1.000000001f }, { 1f, 0f } }; Method_id_330.ValidateMatrix(adjacencyMatrix); }
[Fact] public void ValidateMatrixSymmetricWithLargeDifferenceThrowsArgumentException() { float[,] adjacencyMatrix = { { 0f, 1.000002f }, { 1f, 0f } }; ArgumentException ex = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(adjacencyMatrix)); Assert.Equal("Adjacency matrix must be symmetric!", ex.Message); }
[Fact] public void ValidateMatrixConnectedWithInfinityButOtherFiniteConnectionsPasses() { float[,] adjacencyMatrix = { { 0f, 1f, float.PositiveInfinity }, { 1f, 0f, 2f }, { float.PositiveInfinity, 2f, 0f } }; Method_id_330.ValidateMatrix(adjacencyMatrix); }
[Fact] public void ValidateMatrixDisconnectedGraphWithNaNThrowsArgumentException() { float[,] adjacencyMatrix = { { 0f, 1f, float.NaN }, { 1f, 0f, float.NaN }, { float.NaN, float.NaN, float.NaN } }; ArgumentException ex = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(adjacencyMatrix)); Assert.Equal("Graph must be connected!", ex.Message); }

    }
}
