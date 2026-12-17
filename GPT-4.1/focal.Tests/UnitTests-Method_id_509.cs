using Xunit;

namespace focal.Tests
{
    public class Method_id_509Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleElementMatrices() {
    var instance = new Method_id_509();
    var a = new BigInteger[1,1] { { 2 } };
    var b = new BigInteger[1,1] { { 3 } };
    var d = new BigInteger(5);
    var result = instance.BigMulMatrix(a, b, d);
    Assert.Single(result);
    Assert.Equal(6, result[0,0]);
}
[Fact] public void TestZeroMatrices() {
    var instance = new Method_id_509();
    var a = new BigInteger[2,2] { { 0, 0 }, { 0, 0 } };
    var b = new BigInteger[2,2] { { 0, 0 }, { 0, 0 } };
    var d = new BigInteger(0);
    var result = instance.BigMulMatrix(a, b, d);
    Assert.Equal(0, result[0,0]);
    Assert.Equal(0, result[0,1]);
    Assert.Equal(0, result[1,0]);
    Assert.Equal(0, result[1,1]);
}
[Fact] public void TestNonSquareMatricesMultiplication() {
    var instance = new Method_id_509();
    var a = new BigInteger[2,3] { { 1, 2, 3 }, { 4, 5, 6 } };
    var b = new BigInteger[3,2] { { 7, 8 }, { 9, 10 }, { 11, 12 } };
    var d = new BigInteger(1);
    var result = instance.BigMulMatrix(a, b, d);
    Assert.Equal(58, result[0,0]);
    Assert.Equal(64, result[0,1]);
    Assert.Equal(139, result[1,0]);
    Assert.Equal(154, result[1,1]);
}
[Fact] public void TestNegativeElements() {
    var instance = new Method_id_509();
    var a = new BigInteger[2,2] { { -1, -2 }, { 3, -4 } };
    var b = new BigInteger[2,2] { { 5, -6 }, { 7, 8 } };
    var d = new BigInteger(-3);
    var result = instance.BigMulMatrix(a, b, d);
    Assert.Equal(-19, result[0,0]);
    Assert.Equal(10, result[0,1]);
    Assert.Equal(-13, result[1,0]);
    Assert.Equal(-50, result[1,1]);
}
[Fact] public void TestRectangularResultShape() {
    var instance = new Method_id_509();
    var a = new BigInteger[3,2] { { 1, 2 }, { 3, 4 }, { 5, 6 } };
    var b = new BigInteger[2,3] { { 7, 8, 9 }, { 10, 11, 12 } };
    var d = new BigInteger(1);
    var result = instance.BigMulMatrix(a, b, d);
    Assert.Equal(3, result.GetLength(0));
    Assert.Equal(3, result.GetLength(1));
    Assert.Equal(27, result[0,0]);
    Assert.Equal(30, result[0,1]);
    Assert.Equal(33, result[0,2]);
    Assert.Equal(61, result[1,0]);
    Assert.Equal(68, result[1,1]);
    Assert.Equal(75, result[1,2]);
    Assert.Equal(95, result[2,0]);
    Assert.Equal(106, result[2,1]);
    Assert.Equal(117, result[2,2]);
}

    }
}
