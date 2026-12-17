using Xunit;

namespace focal.Tests
{
    public class Method_id_328Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ValidateGraphThrowsExceptionForNonSquareMatrix() { float[,] adj = { { 1f, 2f, 3f }, { 4f, 5f, 6f } }; ArgumentException ex = Assert.Throws<ArgumentException>(() => Method_id_328.ValidateGraph(adj)); Assert.Equal("Matrix must be square!", ex.Message); }
[Fact] public void ValidateGraphThrowsExceptionForNonSymmetricMatrix() { float[,] adj = { { 1f, 2f }, { 3f, 4f } }; ArgumentException ex = Assert.Throws<ArgumentException>(() => Method_id_328.ValidateGraph(adj)); Assert.Equal("Matrix must be symmetric!", ex.Message); }
[Fact] public void ValidateGraphDoesNotThrowExceptionForSymmetricMatrix() { float[,] adj = { { 1f, 2f, 3f }, { 2f, 4f, 5f }, { 3f, 5f, 6f } }; Method_id_328.ValidateGraph(adj); }
[Fact] public void ValidateGraphDoesNotThrowExceptionForEmptyMatrix() { float[,] adj = new float[0, 0]; Method_id_328.ValidateGraph(adj); }
[Fact] public void ValidateGraphDoesNotThrowExceptionForSingleElementMatrix() { float[,] adj = { { 10f } }; Method_id_328.ValidateGraph(adj); }
[Fact] public void ValidateGraphDoesNotThrowExceptionForSymmetricMatrixWithinTolerance() { float[,] adj = { { 1f, 2.00000005f }, { 2f, 4f } }; Method_id_328.ValidateGraph(adj); }
[Fact] public void ValidateGraphThrowsExceptionForSymmetricMatrixOutsideTolerance() { float[,] adj = { { 1f, 2.0000011f }, { 2f, 4f } }; ArgumentException ex = Assert.Throws<ArgumentException>(() => Method_id_328.ValidateGraph(adj)); Assert.Equal("Matrix must be symmetric!", ex.Message); }

    }
}
