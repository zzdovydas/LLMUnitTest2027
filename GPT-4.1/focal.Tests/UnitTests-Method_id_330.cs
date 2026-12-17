using Xunit;

namespace focal.Tests
{
    public class Method_id_330Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ValidateMatrixThrowsIfMatrixNotSquare() { float[,] nonSquareMatrix = new float[2,3]; Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(nonSquareMatrix)); }
[Fact] public void ValidateMatrixThrowsIfMatrixNotSymmetric() { float[,] asymmetricMatrix = { { 0f, 1f }, { 2f, 0f } }; Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(asymmetricMatrix)); }
[Fact] public void ValidateMatrixThrowsIfGraphNotConnected() { float[,] notConnectedMatrix = { { float.PositiveInfinity, float.PositiveInfinity }, { float.PositiveInfinity, float.PositiveInfinity } }; Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(notConnectedMatrix)); }
[Fact] public void ValidateMatrixValidUndirectedConnectedGraphDoesNotThrow() { float[,] validMatrix = { { 0f, 1f }, { 1f, 0f } }; Method_id_330.ValidateMatrix(validMatrix); }
[Fact] public void ValidateMatrixAllowsDiagonalNonZeroValues() { float[,] matrix = { { 2f, 3f }, { 3f, 2f } }; Method_id_330.ValidateMatrix(matrix); }
[Fact] public void ValidateMatrixHandlesSingleNodeGraph() { float[,] matrix = { { 0f } }; Method_id_330.ValidateMatrix(matrix); }

    }
}
