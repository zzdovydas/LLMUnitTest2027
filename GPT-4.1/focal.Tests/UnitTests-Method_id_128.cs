using Xunit;

namespace focal.Tests
{
    public class Method_id_128Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MatrixIsIdentity_WithIdentityMatrix_ReturnsTrue() { double[,] matrix = new double[,] { { 1, 0 }, { 0, 1 } }; var result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void MatrixIsIdentity_WithNonIdentityMatrix_ReturnsFalseForOffDiagonal() { double[,] matrix = new double[,] { { 1, 2 }, { 0, 1 } }; var result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void MatrixIsIdentity_WithNonIdentityMatrix_ReturnsFalseForDiagonal() { double[,] matrix = new double[,] { { 2, 0 }, { 0, 1 } }; var result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void MatrixIsIdentity_BiggerIdentityMatrix_ReturnsTrue() { double[,] matrix = new double[,] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } }; var result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }
[Fact] public void MatrixIsIdentity_NonSquareMatrix_ReturnsFalse() { double[,] matrix = new double[,] { { 1, 0, 0 }, { 0, 1, 0 } }; var result = Method_id_128.Matrix_IsIdentity(matrix); Assert.False(result); }
[Fact] public void MatrixIsIdentity_EmptyMatrix_ReturnsTrue() { double[,] matrix = new double[0,0]; var result = Method_id_128.Matrix_IsIdentity(matrix); Assert.True(result); }

    }
}
