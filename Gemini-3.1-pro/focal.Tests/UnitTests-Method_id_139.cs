using Xunit;

namespace focal.Tests
{
    public class Method_id_139Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleElementMatrixReturnsElement() { int[,] mat = new int[,] { { 5 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(5, result); }
[Fact] public void TestTwoByTwoMatrixReturnsDeterminant() { int[,] mat = new int[,] { { 1, 2 }, { 3, 4 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(-2, result); }
[Fact] public void TestThreeByThreeMatrixReturnsDeterminant() { int[,] mat = new int[,] { { 6, 1, 1 }, { 4, -2, 5 }, { 2, 8, 7 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(-306, result); }
[Fact] public void TestZeroMatrixReturnsZero() { int[,] mat = new int[,] { { 0, 0, 0 }, { 0, 0, 0 }, { 0, 0, 0 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(0, result); }

    }
}
