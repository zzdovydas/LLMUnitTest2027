using Xunit;

namespace focal.Tests
{
    public class Method_id_328Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNonSquareMatrixThrowsArgumentException() { var adj = new float[2, 3]; var ex = Assert.Throws<ArgumentException>(() => Method_id_328.ValidateGraph(adj)); Assert.Equal("Matrix must be square!", ex.Message); }
[Fact] public void TestAsymmetricMatrixThrowsArgumentException() { var adj = new float[,] { { 0f, 1f }, { 2f, 0f } }; var ex = Assert.Throws<ArgumentException>(() => Method_id_328.ValidateGraph(adj)); Assert.Equal("Matrix must be symmetric!", ex.Message); }
[Fact] public void TestSymmetricMatrixDoesNotThrow() { var adj = new float[,] { { 0f, 1f, 2f }, { 1f, 0f, 3f }, { 2f, 3f, 0f } }; var exception = Record.Exception(() => Method_id_328.ValidateGraph(adj)); Assert.Null(exception); }
[Fact] public void TestAsymmetryInLaterRowThrowsArgumentException() { var adj = new float[,] { { 0f, 1f, 2f }, { 1f, 0f, 3f }, { 2f, 4f, 0f } }; Assert.Throws<ArgumentException>(() => Method_id_328.ValidateGraph(adj)); }
[Fact] public void TestEmptyMatrixDoesNotThrow() { var adj = new float[0, 0]; var exception = Record.Exception(() => Method_id_328.ValidateGraph(adj)); Assert.Null(exception); }
[Fact] public void TestSingleElementMatrixDoesNotThrow() { var adj = new float[,] { { 5f } }; var exception = Record.Exception(() => Method_id_328.ValidateGraph(adj)); Assert.Null(exception); }
[Fact] public void TestDifferenceWithinToleranceDoesNotThrow() { var adj = new float[,] { { 0f, 1f }, { 1.0000001f, 0f } }; var exception = Record.Exception(() => Method_id_328.ValidateGraph(adj)); Assert.Null(exception); }

    }
}
