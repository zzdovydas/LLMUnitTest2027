using Xunit;

namespace focal.Tests
{
    public class Method_id_128Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestIdentityMatrixReturnsTrue() { double[,] matrix = {{1, 0, 0}, {0, 1, 0}, {0, 0, 1}}; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void TestNonIdentityMatrixWithNonZeroOffDiagonalReturnsFalse() { double[,] matrix = {{1, 0, 0}, {0, 1, 1}, {0, 0, 1}}; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void TestNonIdentityMatrixWithNonOneDiagonalReturnsFalse() { double[,] matrix = {{1, 0, 0}, {0, 2, 0}, {0, 0, 1}}; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void TestSingleElementMatrixWithOneReturnsTrue() { double[,] matrix = {{1}}; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void TestSingleElementMatrixWithZeroReturnsFalse() { double[,] matrix = {{0}}; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void TestTwoByTwoIdentityMatrixReturnsTrue() { double[,] matrix = {{1, 0}, {0, 1}}; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void TestTwoByTwoNonIdentityMatrixReturnsFalse() { double[,] matrix = {{1, 1}, {0, 1}}; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void TestAllZeroMatrixReturnsFalse() { double[,] matrix = {{0, 0}, {0, 0}}; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void TestNonSquareMatrixWithMoreRowsReturnsFalse() { double[,] matrix = {{1, 0}, {0, 1}, {0, 0}}; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void TestNonSquareMatrixWithMoreColumnsReturnsFalse() { double[,] matrix = {{1, 0, 0}, {0, 1, 0}}; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void TestFourByFourIdentityMatrixReturnsTrue() { double[,] matrix = {{1, 0, 0, 0}, {0, 1, 0, 0}, {0, 0, 1, 0}, {0, 0, 0, 1}}; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void TestMatrixWithNegativeOneOnDiagonalReturnsFalse() { double[,] matrix = {{-1, 0}, {0, -1}}; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }

    }
}
