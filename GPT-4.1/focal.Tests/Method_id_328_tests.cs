using Xunit;

namespace focal.Tests
{
    public class Method_id_328Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ValidateGraph_NonSquareMatrix_ThrowsArgumentException() { float[,] nonSquare = new float[2,3]; var ex = Assert.Throws<ArgumentException>(() => Method_id_328.ValidateGraph(nonSquare)); Assert.Equal("Matrix must be square!", ex.Message); }
[Fact] public void ValidateGraph_SymmetricSquareMatrix_DoesNotThrow() { float[,] symmetric = new float[,] { { 0f, 1f }, { 1f, 0f } }; Method_id_328.ValidateGraph(symmetric); }
[Fact] public void ValidateGraph_NonSymmetricSquareMatrix_ThrowsArgumentException() { float[,] notSymmetric = new float[,] { { 0f, 2f }, { 1f, 0f } }; var ex = Assert.Throws<ArgumentException>(() => Method_id_328.ValidateGraph(notSymmetric)); Assert.Equal("Matrix must be symmetric!", ex.Message); }
[Fact] public void ValidateGraph_OneByOneMatrix_DoesNotThrow() { float[,] single = new float[,] { { 5f } }; Method_id_328.ValidateGraph(single); }
[Fact] public void ValidateGraph_SymmetricMatrixWithTolerance_DoesNotThrow() { float[,] matrix = new float[,] { { 0f, 1.0000001f }, { 1.00000015f, 0f } }; Method_id_328.ValidateGraph(matrix); }

    }
}
