using Xunit;

namespace focal.Tests
{
    public class Method_id_139Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSingleElementMatrixReturnsElement() { int[,] mat = new int[1, 1] { { 5 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(5, result); }
[Fact] internal void TestTwoByTwoMatrixCalculatesDeterminant() { int[,] mat = new int[2, 2] { { 1, 2 }, { 3, 4 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(-2, result); }
[Fact] internal void TestThreeByThreeMatrixCalculatesDeterminant() { int[,] mat = new int[3, 3] { { 6, 1, 1 }, { 4, -2, 5 }, { 2, 8, 7 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(-306, result); }
[Fact] internal void TestTwoByTwoMatrixWithZeroDeterminant() { int[,] mat = new int[2, 2] { { 1, 2 }, { 2, 4 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(0, result); }
[Fact] internal void TestThreeByThreeIdentityMatrix() { int[,] mat = new int[3, 3] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(1, result); }
[Fact] internal void TestFourByFourMatrixCalculatesDeterminant() { int[,] mat = new int[4, 4] { { 1, 0, 2, -1 }, { 3, 0, 0, 5 }, { 2, 1, 4, -3 }, { 1, 0, 5, 0 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(30, result); }
[Fact] internal void TestTwoByTwoMatrixWithNegativeValues() { int[,] mat = new int[2, 2] { { -3, 2 }, { 1, -4 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(10, result); }
[Fact] internal void TestThreeByThreeMatrixWithAllZeros() { int[,] mat = new int[3, 3] { { 0, 0, 0 }, { 0, 0, 0 }, { 0, 0, 0 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(0, result); }
[Fact] internal void TestSingleElementMatrixWithZero() { int[,] mat = new int[1, 1] { { 0 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(0, result); }
[Fact] internal void TestSingleElementMatrixWithNegativeValue() { int[,] mat = new int[1, 1] { { -7 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(-7, result); }
[Fact] internal void TestThreeByThreeMatrixWithMixedValues() { int[,] mat = new int[3, 3] { { 2, -3, 1 }, { 2, 0, -1 }, { 1, 4, 5 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(49, result); }
[Fact] internal void TestFourByFourIdentityMatrix() { int[,] mat = new int[4, 4] { { 1, 0, 0, 0 }, { 0, 1, 0, 0 }, { 0, 0, 1, 0 }, { 0, 0, 0, 1 } }; int result = Method_id_139.Determinant(mat); Assert.Equal(1, result); }

    }
}
