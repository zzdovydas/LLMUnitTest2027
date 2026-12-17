using Xunit;

namespace focal.Tests
{
    public class Method_id_328Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestValidSymmetricMatrixDoesNotThrow() { float[,] adj = new float[,] { { 1.0f, 2.0f, 3.0f }, { 2.0f, 4.0f, 5.0f }, { 3.0f, 5.0f, 6.0f } }; Method_id_328.ValidateGraph(adj); }
[Fact] internal void TestNonSquareMatrixThrowsArgumentException() { float[,] adj = new float[,] { { 1.0f, 2.0f }, { 3.0f, 4.0f }, { 5.0f, 6.0f } }; var exception = Assert.Throws<ArgumentException>(() => Method_id_328.ValidateGraph(adj)); Assert.Equal("Matrix must be square!", exception.Message); }
[Fact] internal void TestAsymmetricMatrixThrowsArgumentException() { float[,] adj = new float[,] { { 1.0f, 2.0f, 3.0f }, { 5.0f, 4.0f, 5.0f }, { 3.0f, 5.0f, 6.0f } }; var exception = Assert.Throws<ArgumentException>(() => Method_id_328.ValidateGraph(adj)); Assert.Equal("Matrix must be symmetric!", exception.Message); }
[Fact] internal void TestSingleElementMatrixDoesNotThrow() { float[,] adj = new float[,] { { 1.0f } }; Method_id_328.ValidateGraph(adj); }
[Fact] internal void TestTwoByTwoSymmetricMatrixDoesNotThrow() { float[,] adj = new float[,] { { 1.0f, 2.0f }, { 2.0f, 3.0f } }; Method_id_328.ValidateGraph(adj); }
[Fact] internal void TestTwoByTwoAsymmetricMatrixThrowsArgumentException() { float[,] adj = new float[,] { { 1.0f, 2.0f }, { 3.0f, 4.0f } }; var exception = Assert.Throws<ArgumentException>(() => Method_id_328.ValidateGraph(adj)); Assert.Equal("Matrix must be symmetric!", exception.Message); }
[Fact] internal void TestMatrixWithSmallDifferenceWithinToleranceDoesNotThrow() { float[,] adj = new float[,] { { 1.0f, 2.0f }, { 2.0000001f, 3.0f } }; Method_id_328.ValidateGraph(adj); }
[Fact] internal void TestMatrixWithDifferenceExceedingToleranceThrowsArgumentException() { float[,] adj = new float[,] { { 1.0f, 2.0f }, { 2.000001f, 3.0f } }; var exception = Assert.Throws<ArgumentException>(() => Method_id_328.ValidateGraph(adj)); Assert.Equal("Matrix must be symmetric!", exception.Message); }
[Fact] internal void TestEmptyMatrixDoesNotThrow() { float[,] adj = new float[0, 0]; Method_id_328.ValidateGraph(adj); }
[Fact] internal void TestLargeSymmetricMatrixDoesNotThrow() { float[,] adj = new float[,] { { 1.0f, 2.0f, 3.0f, 4.0f }, { 2.0f, 5.0f, 6.0f, 7.0f }, { 3.0f, 6.0f, 8.0f, 9.0f }, { 4.0f, 7.0f, 9.0f, 10.0f } }; Method_id_328.ValidateGraph(adj); }
[Fact] internal void TestMatrixWithZeroValuesSymmetricDoesNotThrow() { float[,] adj = new float[,] { { 0.0f, 0.0f, 0.0f }, { 0.0f, 0.0f, 0.0f }, { 0.0f, 0.0f, 0.0f } }; Method_id_328.ValidateGraph(adj); }
[Fact] internal void TestMatrixWithNegativeValuesSymmetricDoesNotThrow() { float[,] adj = new float[,] { { -1.0f, -2.0f }, { -2.0f, -3.0f } }; Method_id_328.ValidateGraph(adj); }

    }
}
