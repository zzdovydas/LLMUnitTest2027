using Xunit;

namespace focal.Tests
{
    public class Method_id_330Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullMatrixThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_330.ValidateMatrix(null)); }
[Fact] public void TestMatrixNotSquareThrowsArgumentException() { var matrix = new float[2, 3]; Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(matrix)); }
[Fact] public void TestMatrixNotSymmetricThrowsArgumentException() { var matrix = new float[,] { { 1f, 2f }, { 3f, 4f } }; Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(matrix)); }
[Fact] public void TestGraphNotConnectedThrowsArgumentException() { var matrix = new float[,] { { float.NaN, float.NaN }, { float.NaN, float.NaN } }; Assert.Throws<ArgumentException>(() => Method_id_330.ValidateMatrix(matrix)); }
[Fact] public void TestValidMatrixDoesNotThrow() { var matrix = new float[,] { { 1f, 2f }, { 2f, 4f } }; var exception = Record.Exception(() => Method_id_330.ValidateMatrix(matrix)); Assert.Null(exception); }
[Fact] public void TestEmptyMatrixDoesNotThrow() { var matrix = new float[0, 0]; var exception = Record.Exception(() => Method_id_330.ValidateMatrix(matrix)); Assert.Null(exception); }
[Fact] public void TestAlmostSymmetricMatrixDoesNotThrow() { var matrix = new float[,] { { 1f, 0.0000005f }, { 0f, 1f } }; var exception = Record.Exception(() => Method_id_330.ValidateMatrix(matrix)); Assert.Null(exception); }

    }
}
