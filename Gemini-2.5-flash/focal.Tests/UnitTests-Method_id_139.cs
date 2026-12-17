using Xunit;

namespace focal.Tests
{
    public class Method_id_139Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestOneByOneMatrixReturnsValue() { int[,] mat = {{7}}; int expected = 7; int actual = Method_id_139.Determinant(mat); Assert.Equal(expected, actual); }
[Fact] public void TestTwoByTwoMatrixReturnsCorrectDeterminant() { int[,] mat = {{1, 2}, {3, 4}}; int expected = -2; int actual = Method_id_139.Determinant(mat); Assert.Equal(expected, actual); }
[Fact] public void TestTwoByTwoIdentityMatrixReturnsOne() { int[,] mat = {{1, 0}, {0, 1}}; int expected = 1; int actual = Method_id_139.Determinant(mat); Assert.Equal(expected, actual); }
[Fact] public void TestThreeByThreeMatrixReturnsCorrectDeterminant() { int[,] mat = {{6, 1, 1}, {4, -2, 5}, {2, 8, 7}}; int expected = -306; int actual = Method_id_139.Determinant(mat); Assert.Equal(expected, actual); }
[Fact] public void TestThreeByThreeMatrixWithZeroDeterminantReturnsZero() { int[,] mat = {{1, 2, 3}, {4, 5, 6}, {7, 8, 9}}; int expected = 0; int actual = Method_id_139.Determinant(mat); Assert.Equal(expected, actual); }

    }
}
