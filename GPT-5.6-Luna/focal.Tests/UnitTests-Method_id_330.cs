using Xunit;

namespace focal.Tests
{
    public class Method_id_330Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullMatrixThrowsNullReferenceException() { float[,] matrix = null; var exception = Assert.Throws<NullReferenceException>(() => Method_id_330.ValidateMatrix(matrix)); Assert.NotNull(exception); }
[Fact] void TestNonSquareMatrixThrowsArgumentException() { var matrix = new float[2, 3]; var exception = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(matrix)); Assert.Equal("Adjacency matrix must be square!", exception.Message); }
[Fact] void TestEmptySquareMatrixReturnsWithoutException() { var matrix = new float[0, 0]; var exception = Record.Exception(() => Method_id_330.ValidateMatrix(matrix)); Assert.Null(exception); }
[Fact] void TestSymmetricFiniteMatrixReturnsWithoutException() { var matrix = new float[,] { { 0f, 1f }, { 1f, 0f } }; var exception = Record.Exception(() => Method_id_330.ValidateMatrix(matrix)); Assert.Null(exception); }
[Fact] void TestNearSymmetricMatrixWithinToleranceReturnsWithoutException() { var matrix = new float[,] { { 0f, 1f }, { 1.0000005f, 0f } }; var exception = Record.Exception(() => Method_id_330.ValidateMatrix(matrix)); Assert.Null(exception); }
[Fact] void TestNonsymmetricMatrixThrowsArgumentException() { var matrix = new float[,] { { 0f, 1f }, { 2f, 0f } }; var exception = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(matrix)); Assert.Equal("Adjacency matrix must be symmetric!", exception.Message); }
[Fact] void TestMatrixWithNoFiniteEntriesThrowsArgumentException() { var matrix = new float[,] { { float.NaN, float.NaN }, { float.NaN, float.NaN } }; var exception = Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(matrix)); Assert.Equal("Graph must be connected!", exception.Message); }
[Fact] void TestNonFiniteDiagonalWithFiniteEdgesReturnsWithoutException() { var matrix = new float[,] { { float.PositiveInfinity, 1f }, { 1f, float.PositiveInfinity } }; var exception = Record.Exception(() => Method_id_330.ValidateMatrix(matrix)); Assert.Null(exception); }

    }
}
