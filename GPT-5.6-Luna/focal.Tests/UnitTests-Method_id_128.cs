using Xunit;

namespace focal.Tests
{
    public class Method_id_128Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestTwoByTwoIdentityReturnsTrue() { var matrix = new double[,] { { 1, 0 }, { 0, 1 } }; var result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] void TestDiagonalNonOneReturnsFalse() { var matrix = new double[,] { { 0, 0 }, { 0, 1 } }; var result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] void TestOffDiagonalNonZeroReturnsFalse() { var matrix = new double[,] { { 1, 1 }, { 0, 1 } }; var result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] void TestSingleElementIdentityReturnsTrue() { var matrix = new double[,] { { 1 } }; var result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] void TestSingleElementNonOneReturnsFalse() { var matrix = new double[,] { { 0 } }; var result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] void TestEmptyMatrixReturnsTrue() { var matrix = new double[0, 0]; var result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] void TestRectangularMatrixWithExpectedValuesReturnsTrue() { var matrix = new double[,] { { 1, 0, 0 }, { 0, 1, 0 } }; var result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] void TestNullMatrixThrowsNullReferenceException() { Assert.Throws<System.NullReferenceException>(() => Method_id_128.Matrix_IsIdentity(null)); }

    }
}
