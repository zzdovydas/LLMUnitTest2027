using Xunit;

namespace focal.Tests
{
    public class Method_id_509Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestTwoByTwoMultiplication() { var obj = new Method_id_509(); var a = new BigInteger[,] { { 1, 2 }, { 3, 4 } }; var b = new BigInteger[,] { { 5, 6 }, { 7, 8 } }; var result = obj.BigMulMatrix(a, b, 0); Assert.Equal(new BigInteger(19), result[0, 0]); Assert.Equal(new BigInteger(22), result[0, 1]); Assert.Equal(new BigInteger(43), result[1, 0]); Assert.Equal(new BigInteger(50), result[1, 1]); }
[Fact] public void TestSingleElementMultiplication() { var obj = new Method_id_509(); var a = new BigInteger[,] { { 7 } }; var b = new BigInteger[,] { { 6 } }; var result = obj.BigMulMatrix(a, b, 0); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(new BigInteger(42), result[0, 0]); }
[Fact] public void TestIdentityMatrixReturnsSameMatrixWithMoreRows() { var obj = new Method_id_509(); var a = new BigInteger[,] { { 1, 2 }, { 3, 4 }, { 5, 6 } }; var b = new BigInteger[,] { { 1, 0 }, { 0, 1 } }; var result = obj.BigMulMatrix(a, b, 0); Assert.Equal(3, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); for (int i = 0; i < 3; i++) { for (int j = 0; j < 2; j++) { Assert.Equal(a[i, j], result[i, j]); } } }
[Fact] public void TestBigNumbersMultiplication() { var obj = new Method_id_509(); var big = BigInteger.Pow(10, 20); var a = new BigInteger[,] { { big } }; var b = new BigInteger[,] { { big } }; var result = obj.BigMulMatrix(a, b, 0); Assert.Equal(BigInteger.Pow(10, 40), result[0, 0]); }
[Fact] public void TestThreeByThreeWithNegativesAndZeros() { var obj = new Method_id_509(); var a = new BigInteger[,] { { 1, -2, 3 }, { 0, 0, 0 }, { 4, 5, -6 } }; var b = new BigInteger[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } }; var result = obj.BigMulMatrix(a, b, 0); Assert.Equal(new BigInteger(14), result[0, 0]); Assert.Equal(new BigInteger(16), result[0, 1]); Assert.Equal(new BigInteger(18), result[0, 2]); Assert.Equal(new BigInteger(0), result[1, 0]); Assert.Equal(new BigInteger(0), result[1, 1]); Assert.Equal(new BigInteger(0), result[1, 2]); Assert.Equal(new BigInteger(-18), result[2, 0]); Assert.Equal(new BigInteger(-15), result[2, 1]); Assert.Equal(new BigInteger(-12), result[2, 2]); }
[Fact] public void TestEmptyMatricesReturnEmptyResult() { var obj = new Method_id_509(); var a = new BigInteger[0, 0]; var b = new BigInteger[0, 0]; var result = obj.BigMulMatrix(a, b, 0); Assert.Equal(0, result.GetLength(0)); Assert.Equal(0, result.GetLength(1)); }
[Fact] public void TestNonSquareSecondMatrixWithMoreRowsThrowsIndexOutOfRangeException() { var obj = new Method_id_509(); var a = new BigInteger[,] { { 1, 2, 3 } }; var b = new BigInteger[,] { { 1, 2 }, { 3, 4 }, { 5, 6 } }; Assert.Throws<IndexOutOfRangeException>(() => obj.BigMulMatrix(a, b, 0)); }
[Fact] public void TestNonSquareSecondMatrixWithMoreColumnsThrowsIndexOutOfRangeException() { var obj = new Method_id_509(); var a = new BigInteger[,] { { 1, 2 } }; var b = new BigInteger[,] { { 1, 2, 3 }, { 4, 5, 6 } }; Assert.Throws<IndexOutOfRangeException>(() => obj.BigMulMatrix(a, b, 0)); }
[Fact] public void TestFirstMatrixWithTooFewColumnsThrowsIndexOutOfRangeException() { var obj = new Method_id_509(); var a = new BigInteger[,] { { 1 }, { 2 } }; var b = new BigInteger[,] { { 1, 2 }, { 3, 4 } }; Assert.Throws<IndexOutOfRangeException>(() => obj.BigMulMatrix(a, b, 0)); }
[Fact] public void TestNullFirstMatrixThrowsNullReferenceException() { var obj = new Method_id_509(); var b = new BigInteger[,] { { 1 } }; Assert.Throws<NullReferenceException>(() => obj.BigMulMatrix(null, b, 0)); }

    }
}
