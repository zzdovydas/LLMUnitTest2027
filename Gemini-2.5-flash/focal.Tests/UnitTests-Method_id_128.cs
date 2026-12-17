using Xunit;

namespace focal.Tests
{
    public class Method_id_128Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestStandardIdentityMatrixReturnsTrue() { double[,] matrix = { { 1.0, 0.0, 0.0 }, { 0.0, 1.0, 0.0 }, { 0.0, 0.0, 1.0 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void TestNonIdentityMatrixDiagonalElementNotOneReturnsFalse() { double[,] matrix = { { 0.0, 0.0 }, { 0.0, 1.0 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void TestNonIdentityMatrixOffDiagonalElementNotZeroReturnsFalse() { double[,] matrix = { { 1.0, 1.0 }, { 0.0, 1.0 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void TestEmptyMatrixReturnsTrue() { double[,] matrix = new double[0, 0]; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void TestOneByOneIdentityMatrixReturnsTrue() { double[,] matrix = { { 1.0 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void TestOneByOneNonIdentityMatrixReturnsFalse() { double[,] matrix = { { 0.0 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void TestWideIdentityLikeMatrixReturnsTrue() { double[,] matrix = { { 1.0, 0.0, 0.0 }, { 0.0, 1.0, 0.0 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void TestTallIdentityLikeMatrixReturnsTrue() { double[,] matrix = { { 1.0, 0.0 }, { 0.0, 1.0 }, { 0.0, 0.0 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void TestNonIdentityWideMatrixReturnsFalse() { double[,] matrix = { { 1.0, 0.0, 1.0 }, { 0.0, 1.0, 0.0 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void TestNonIdentityTallMatrixReturnsFalse() { double[,] matrix = { { 1.0, 0.0 }, { 0.0, 1.0 }, { 0.0, 1.0 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }

    }
}
