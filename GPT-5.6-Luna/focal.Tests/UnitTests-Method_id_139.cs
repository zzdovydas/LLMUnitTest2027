using Xunit;

namespace focal.Tests
{
    public class Method_id_139Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestOneByOneMatrixReturnsElement() { int[,] matrix = new int[,] { { 7 } }; int result = Method_id_139.Determinant(matrix); Assert.Equal(7, result); }
[Fact] void TestTwoByTwoMatrixCalculatesDeterminant() { int[,] matrix = new int[,] { { 1, 2 }, { 3, 4 } }; int result = Method_id_139.Determinant(matrix); Assert.Equal(-2, result); }
[Fact] void TestThreeByThreeMatrixCalculatesDeterminant() { int[,] matrix = new int[,] { { 6, 1, 1 }, { 4, -2, 5 }, { 2, 8, 7 } }; int result = Method_id_139.Determinant(matrix); Assert.Equal(-306, result); }
[Fact] void TestFourByFourIdentityMatrixReturnsOne() { int[,] matrix = new int[,] { { 1, 0, 0, 0 }, { 0, 1, 0, 0 }, { 0, 0, 1, 0 }, { 0, 0, 0, 1 } }; int result = Method_id_139.Determinant(matrix); Assert.Equal(1, result); }
[Fact] void TestZeroRowMatrixReturnsZero() { int[,] matrix = new int[0, 0]; int result = Method_id_139.Determinant(matrix); Assert.Equal(0, result); }
[Fact] void TestOneRowNonSquareMatrixReturnsFirstElement() { int[,] matrix = new int[,] { { 42, 99 } }; int result = Method_id_139.Determinant(matrix); Assert.Equal(42, result); }
[Fact] void TestNullMatrixThrowsNullReferenceException() { int[,] matrix = null; System.NullReferenceException exception = Assert.Throws<System.NullReferenceException>(() => Method_id_139.Determinant(matrix)); Assert.NotNull(exception); }

    }
}
