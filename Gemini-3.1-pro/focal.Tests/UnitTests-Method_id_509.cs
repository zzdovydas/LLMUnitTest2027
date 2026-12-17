using Xunit;

namespace focal.Tests
{
    public class Method_id_509Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestBigMulMatrixWithSquareMatricesReturnsCorrectResult()
{
    var instance = new Method_id_509();
    var a = new System.Numerics.BigInteger[,] { { 1, 2 }, { 3, 4 } };
    var b = new System.Numerics.BigInteger[,] { { 5, 6 }, { 7, 8 } };
    var d = new System.Numerics.BigInteger(0);
    var result = instance.BigMulMatrix(a, b, d);
    Assert.Equal(new System.Numerics.BigInteger(19), result[0, 0]);
    Assert.Equal(new System.Numerics.BigInteger(22), result[0, 1]);
    Assert.Equal(new System.Numerics.BigInteger(43), result[1, 0]);
    Assert.Equal(new System.Numerics.BigInteger(50), result[1, 1]);
}
[Fact]
public void TestBigMulMatrixWithEmptyMatricesReturnsEmpty()
{
    var instance = new Method_id_509();
    var a = new System.Numerics.BigInteger[0, 0];
    var b = new System.Numerics.BigInteger[0, 0];
    var d = new System.Numerics.BigInteger(0);
    var result = instance.BigMulMatrix(a, b, d);
    Assert.Equal(0, result.GetLength(0));
    Assert.Equal(0, result.GetLength(1));
}
[Fact]
public void TestBigMulMatrixWithNonSquareMatrixThrowsIndexOutOfRangeException()
{
    var instance = new Method_id_509();
    var a = new System.Numerics.BigInteger[,] { { 1, 2, 3 } };
    var b = new System.Numerics.BigInteger[,] { { 1, 2 }, { 3, 4 }, { 5, 6 } };
    var d = new System.Numerics.BigInteger(0);
    Assert.Throws<System.IndexOutOfRangeException>(() => instance.BigMulMatrix(a, b, d));
}
[Fact]
public void TestBigMulMatrixWithNullInputThrowsNullReferenceException()
{
    var instance = new Method_id_509();
    var b = new System.Numerics.BigInteger[0, 0];
    var d = new System.Numerics.BigInteger(0);
    Assert.Throws<System.NullReferenceException>(() => instance.BigMulMatrix(null, b, d));
}

    }
}
