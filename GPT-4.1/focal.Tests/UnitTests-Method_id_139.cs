using Xunit;

namespace focal.Tests
{
    public class Method_id_139Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestOneByOneMatrixReturnsElement() { int[,] mat = new int[,] { { 7 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(7, result); }
[Fact] public void TestTwoByTwoMatrixReturnsCorrectDeterminant() { int[,] mat = new int[,] { { 4, 6 }, { 3, 8 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(14, result); }
[Fact] public void TestThreeByThreeMatrixReturnsCorrectDeterminant() { int[,] mat = new int[,] { { 6, 1, 1 }, { 4, -2, 5 }, { 2, 8, 7 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(-306, result); }
[Fact] public void TestNegativeDeterminant() { int[,] mat = new int[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(0, result); }
[Fact] public void TestSingularMatrixReturnsZero() { int[,] mat = new int[,] { { 2, 2 }, { 2, 2 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(0, result); }
[Fact] public void TestMatrixWithNegativeNumbersReturnsCorrectDeterminant() { int[,] mat = new int[,] { { -2, 2, -3 }, { -1, 1, 3 }, { 2, 0, -1 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(18, result); }

    }
}
