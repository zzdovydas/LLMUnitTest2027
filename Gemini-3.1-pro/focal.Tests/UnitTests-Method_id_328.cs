using Xunit;

namespace focal.Tests
{
    public class Method_id_328Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValidateGraphNonSquareMatrixThrowsArgumentException() { float[,] adj = new float[2, 3]; var exception = Assert.Throws<ArgumentException>(() => Method_id_328.ValidateGraph(adj)); Assert.Equal("Matrix must be square!", exception.Message); }
[Fact] public void TestValidateGraphAsymmetricMatrixThrowsArgumentException() { float[,] adj = new float[,] { { 1f, 2f }, { 3f, 4f } }; var exception = Assert.Throws<ArgumentException>(() => Method_id_328.ValidateGraph(adj)); Assert.Equal("Matrix must be symmetric!", exception.Message); }
[Fact] public void TestValidateGraphSymmetricMatrixDoesNotThrow() { float[,] adj = new float[,] { { 1f, 2f, 3f }, { 2f, 4f, 5f }, { 3f, 5f, 6f } }; var exception = Record.Exception(() => Method_id_328.ValidateGraph(adj)); Assert.Null(exception); }
[Fact] public void TestValidateGraphSingleElementMatrixDoesNotThrow() { float[,] adj = new float[,] { { 1f } }; var exception = Record.Exception(() => Method_id_328.ValidateGraph(adj)); Assert.Null(exception); }
[Fact] public void TestValidateGraphEmptyMatrixDoesNotThrow() { float[,] adj = new float[0, 0]; var exception = Record.Exception(() => Method_id_328.ValidateGraph(adj)); Assert.Null(exception); }

    }
}
