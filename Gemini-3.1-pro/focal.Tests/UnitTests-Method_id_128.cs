using Xunit;

namespace focal.Tests
{
    public class Method_id_128Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValidIdentityMatrixReturnsTrue() { double[,] matrix = new double[,] { { 1, 0 }, { 0, 1 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void TestMatrixWithIncorrectDiagonalReturnsFalse() { double[,] matrix = new double[,] { { 2, 0 }, { 0, 1 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void TestMatrixWithIncorrectNonDiagonalReturnsFalse() { double[,] matrix = new double[,] { { 1, 2 }, { 0, 1 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void TestEmptyMatrixReturnsTrue() { double[,] matrix = new double[0, 0]; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void TestSingleElementIdentityMatrixReturnsTrue() { double[,] matrix = new double[,] { { 1 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void TestSingleElementNonIdentityMatrixReturnsFalse() { double[,] matrix = new double[,] { { 5 } }; bool result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }

    }
}
