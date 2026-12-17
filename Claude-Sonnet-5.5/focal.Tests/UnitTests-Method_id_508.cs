using Xunit;

namespace focal.Tests
{
    public class Method_id_508Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMulMatrixSquareMatricesReturnsProduct() { var instance = new Method_id_508(); var a = new long[,] { { 1, 2 }, { 3, 4 } }; var b = new long[,] { { 5, 6 }, { 7, 8 } }; var result = instance.MulMatrix(a, b, 1000); Assert.Equal(2, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(19L, result[0, 0]); Assert.Equal(22L, result[0, 1]); Assert.Equal(43L, result[1, 0]); Assert.Equal(50L, result[1, 1]); }
[Fact] public void TestMulMatrixIdentityReturnsSameMatrix() { var instance = new Method_id_508(); var a = new long[,] { { 2, 3 }, { 4, 5 } }; var identity = new long[,] { { 1, 0 }, { 0, 1 } }; var result = instance.MulMatrix(a, identity, 7); Assert.Equal(2L, result[0, 0]); Assert.Equal(3L, result[0, 1]); Assert.Equal(4L, result[1, 0]); Assert.Equal(5L, result[1, 1]); }
[Fact] public void TestMulMatrixSingleElementReturnsProduct() { var instance = new Method_id_508(); var a = new long[,] { { 6 } }; var b = new long[,] { { 7 } }; var result = instance.MulMatrix(a, b, 1); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(42L, result[0, 0]); }
[Fact] public void TestMulMatrixZeroMatrixReturnsZeros() { var instance = new Method_id_508(); var a = new long[,] { { 1, 2 }, { 3, 4 } }; var b = new long[,] { { 0, 0 }, { 0, 0 } }; var result = instance.MulMatrix(a, b, 5); Assert.Equal(0L, result[0, 0]); Assert.Equal(0L, result[0, 1]); Assert.Equal(0L, result[1, 0]); Assert.Equal(0L, result[1, 1]); }
[Fact] public void TestMulMatrixTallAMatrixWithSquareBReturnsCorrectShape() { var instance = new Method_id_508(); var a = new long[,] { { 1, 2 }, { 3, 4 }, { 5, 6 } }; var b = new long[,] { { 1, 0 }, { 0, 1 } }; var result = instance.MulMatrix(a, b, 3); Assert.Equal(3, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(1L, result[0, 0]); Assert.Equal(2L, result[0, 1]); Assert.Equal(3L, result[1, 0]); Assert.Equal(4L, result[1, 1]); Assert.Equal(5L, result[2, 0]); Assert.Equal(6L, result[2, 1]); }
[Fact] public void TestMulMatrixNegativeValuesReturnsCorrectProduct() { var instance = new Method_id_508(); var a = new long[,] { { -1, 2 }, { 3, -4 } }; var b = new long[,] { { 5, -6 }, { -7, 8 } }; var result = instance.MulMatrix(a, b, 10); Assert.Equal(-19L, result[0, 0]); Assert.Equal(22L, result[0, 1]); Assert.Equal(43L, result[1, 0]); Assert.Equal(-50L, result[1, 1]); }
[Fact] public void TestMulMatrixBWithMoreColumnsThanRowsThrowsIndexOutOfRange() { var instance = new Method_id_508(); var a = new long[,] { { 1, 2 }, { 3, 4 } }; var b = new long[,] { { 1, 2, 3 }, { 4, 5, 6 } }; Assert.Throws<IndexOutOfRangeException>(() => instance.MulMatrix(a, b, 1)); }
[Fact] public void TestMulMatrixBWithMoreRowsThanColumnsThrowsIndexOutOfRange() { var instance = new Method_id_508(); var a = new long[,] { { 1, 2, 3 }, { 4, 5, 6 } }; var b = new long[,] { { 1, 2 }, { 3, 4 }, { 5, 6 } }; Assert.Throws<IndexOutOfRangeException>(() => instance.MulMatrix(a, b, 1)); }
[Fact] public void TestMulMatrixAWithTooFewColumnsThrowsIndexOutOfRange() { var instance = new Method_id_508(); var a = new long[,] { { 1 }, { 2 } }; var b = new long[,] { { 1, 2 }, { 3, 4 } }; Assert.Throws<IndexOutOfRangeException>(() => instance.MulMatrix(a, b, 1)); }

    }
}
