using Xunit;

namespace focal.Tests
{
    public class Method_id_128Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestIdentityMatrixReturnsTrue() { double[,] matrix = new double[,] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void TestDiagonalNotOneReturnsFalse() { double[,] matrix = new double[,] { { 1, 0 }, { 0, 2 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void TestOffDiagonalNonZeroReturnsFalse() { double[,] matrix = new double[,] { { 1, 5 }, { 0, 1 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void TestEmptyMatrixReturnsTrue() { double[,] matrix = new double[0, 0]; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void TestSingleElementOneReturnsTrue() { double[,] matrix = new double[,] { { 1 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void TestSingleElementZeroReturnsFalse() { double[,] matrix = new double[,] { { 0 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void TestNonSquareMatrixWithIdentityPatternReturnsTrue() { double[,] matrix = new double[,] { { 1, 0, 0 }, { 0, 1, 0 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }

    }
}
