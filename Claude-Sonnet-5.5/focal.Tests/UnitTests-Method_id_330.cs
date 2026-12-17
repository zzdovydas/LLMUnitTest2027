using Xunit;

namespace focal.Tests
{
    public class Method_id_330Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNonSquareMatrixThrowsArgumentException() { var matrix = new float[2, 3] { { 1f, 2f, 3f }, { 4f, 5f, 6f } }; var ex = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(matrix)); Assert.Equal("Adjacency matrix must be square!", ex.Message); }
[Fact] public void TestAsymmetricMatrixThrowsArgumentException() { var matrix = new float[2, 2] { { 0f, 1f }, { 2f, 0f } }; var ex = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(matrix)); Assert.Equal("Adjacency matrix must be symmetric!", ex.Message); }
[Fact] public void TestDisconnectedNodeThrowsArgumentException() { var matrix = new float[2, 2] { { float.PositiveInfinity, float.PositiveInfinity }, { float.PositiveInfinity, float.PositiveInfinity } }; var ex = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(matrix)); Assert.Equal("Graph must be connected!", ex.Message); }
[Fact] public void TestValidSymmetricConnectedMatrixDoesNotThrow() { var matrix = new float[3, 3] { { 0f, 1f, 2f }, { 1f, 0f, 3f }, { 2f, 3f, 0f } }; var exception = Record.Exception(() => Method_id_330.ValidateMatrix(matrix)); Assert.Null(exception); }
[Fact] public void TestValidMatrixWithInfinityEntriesDoesNotThrow() { var inf = float.PositiveInfinity; var matrix = new float[3, 3] { { inf, 1f, inf }, { 1f, inf, 2f }, { inf, 2f, inf } }; var exception = Record.Exception(() => Method_id_330.ValidateMatrix(matrix)); Assert.Null(exception); }
[Fact] public void TestEmptyMatrixDoesNotThrow() { var matrix = new float[0, 0]; var exception = Record.Exception(() => Method_id_330.ValidateMatrix(matrix)); Assert.Null(exception); }
[Fact] public void TestSingleFiniteElementMatrixDoesNotThrow() { var matrix = new float[1, 1] { { 5f } }; var exception = Record.Exception(() => Method_id_330.ValidateMatrix(matrix)); Assert.Null(exception); }
[Fact] public void TestRowWithOnlyLaterFiniteValueIsConnected() { var inf = float.PositiveInfinity; var matrix = new float[2, 2] { { inf, 4f }, { 4f, inf } }; var exception = Record.Exception(() => Method_id_330.ValidateMatrix(matrix)); Assert.Null(exception); }

    }
}
