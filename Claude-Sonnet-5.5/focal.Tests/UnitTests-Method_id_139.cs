using Xunit;

namespace focal.Tests
{
    public class Method_id_139Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleElementMatrixReturnsElement() { int[,] mat = new int[,] { { 5 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(5, result); }
[Fact] public void TestTwoByTwoMatrixReturnsCorrectDeterminant() { int[,] mat = new int[,] { { 1, 2 }, { 3, 4 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(-2, result); }
[Fact] public void TestThreeByThreeMatrixReturnsCorrectDeterminant() { int[,] mat = new int[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 10 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(-3, result); }
[Fact] public void TestIdentityThreeByThreeReturnsOne() { int[,] mat = new int[,] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(1, result); }
[Fact] public void TestZeroTwoByTwoMatrixReturnsZero() { int[,] mat = new int[,] { { 0, 0 }, { 0, 0 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(0, result); }
[Fact] public void TestSingularTwoByTwoMatrixReturnsZero() { int[,] mat = new int[,] { { 1, 2 }, { 2, 4 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(0, result); }
[Fact] public void TestNegativeValuesTwoByTwoMatrix() { int[,] mat = new int[,] { { -1, -2 }, { -3, -4 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(-2, result); }
[Fact] public void TestFourByFourDiagonalMatrixReturnsProductOfDiagonal() { int[,] mat = new int[,] { { 2, 0, 0, 0 }, { 0, 3, 0, 0 }, { 0, 0, 4, 0 }, { 0, 0, 0, 5 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(120, result); }
[Fact] public void TestFourByFourIdentityReturnsOne() { int[,] mat = new int[,] { { 1, 0, 0, 0 }, { 0, 1, 0, 0 }, { 0, 0, 1, 0 }, { 0, 0, 0, 1 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(1, result); }

    }
}
