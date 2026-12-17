using Xunit;

namespace focal.Tests
{
    public class Method_id_508Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestMultiplyTwoSquareMatrices() { var instance = new Method_id_508(); var a = new long[,] {{1, 2}, {3, 4}}; var b = new long[,] {{5, 6}, {7, 8}}; var result = instance.MulMatrix(a, b, 0); Assert.Equal(19, result[0, 0]); Assert.Equal(22, result[0, 1]); Assert.Equal(43, result[1, 0]); Assert.Equal(50, result[1, 1]); }
[Fact] internal void TestMultiplyRectangularMatrices() { var instance = new Method_id_508(); var a = new long[,] {{1, 2, 3}, {4, 5, 6}}; var b = new long[,] {{7, 8}, {9, 10}, {11, 12}}; var result = instance.MulMatrix(a, b, 0); Assert.Equal(58, result[0, 0]); Assert.Equal(64, result[0, 1]); Assert.Equal(139, result[1, 0]); Assert.Equal(154, result[1, 1]); }
[Fact] internal void TestMultiplyWithZeroMatrix() { var instance = new Method_id_508(); var a = new long[,] {{0, 0}, {0, 0}}; var b = new long[,] {{1, 2}, {3, 4}}; var result = instance.MulMatrix(a, b, 0); Assert.Equal(0, result[0, 0]); Assert.Equal(0, result[0, 1]); Assert.Equal(0, result[1, 0]); Assert.Equal(0, result[1, 1]); }
[Fact] internal void TestMultiplyWithIdentityMatrix() { var instance = new Method_id_508(); var a = new long[,] {{1, 2}, {3, 4}}; var b = new long[,] {{1, 0}, {0, 1}}; var result = instance.MulMatrix(a, b, 0); Assert.Equal(1, result[0, 0]); Assert.Equal(2, result[0, 1]); Assert.Equal(3, result[1, 0]); Assert.Equal(4, result[1, 1]); }
[Fact] internal void TestMultiplySingleElementMatrices() { var instance = new Method_id_508(); var a = new long[,] {{5}}; var b = new long[,] {{3}}; var result = instance.MulMatrix(a, b, 0); Assert.Equal(15, result[0, 0]); }
[Fact] internal void TestMultiplyWithNegativeValues() { var instance = new Method_id_508(); var a = new long[,] {{-1, 2}, {3, -4}}; var b = new long[,] {{5, -6}, {-7, 8}}; var result = instance.MulMatrix(a, b, 0); Assert.Equal(-19, result[0, 0]); Assert.Equal(22, result[0, 1]); Assert.Equal(43, result[1, 0]); Assert.Equal(-50, result[1, 1]); }
[Fact] internal void TestMultiplyNonSquareMatrices() { var instance = new Method_id_508(); var a = new long[,] {{1, 2}}; var b = new long[,] {{3}, {4}}; var result = instance.MulMatrix(a, b, 0); Assert.Equal(11, result[0, 0]); }
[Fact] internal void TestMultiplyThreeByOneWithOneByTwo() { var instance = new Method_id_508(); var a = new long[,] {{1}, {2}, {3}}; var b = new long[,] {{4, 5}}; var result = instance.MulMatrix(a, b, 0); Assert.Equal(4, result[0, 0]); Assert.Equal(5, result[0, 1]); Assert.Equal(8, result[1, 0]); Assert.Equal(10, result[1, 1]); Assert.Equal(12, result[2, 0]); Assert.Equal(15, result[2, 1]); }
[Fact] internal void TestMultiplyWithLargeValues() { var instance = new Method_id_508(); var a = new long[,] {{1000000, 2000000}, {3000000, 4000000}}; var b = new long[,] {{5000000, 6000000}, {7000000, 8000000}}; var result = instance.MulMatrix(a, b, 0); Assert.Equal(19000000000000, result[0, 0]); Assert.Equal(22000000000000, result[0, 1]); Assert.Equal(43000000000000, result[1, 0]); Assert.Equal(50000000000000, result[1, 1]); }
[Fact] internal void TestMultiplyTwoByThreeWithThreeByTwo() { var instance = new Method_id_508(); var a = new long[,] {{1, 0, 2}, {-1, 3, 1}}; var b = new long[,] {{3, 1}, {2, 1}, {1, 0}}; var result = instance.MulMatrix(a, b, 0); Assert.Equal(5, result[0, 0]); Assert.Equal(1, result[0, 1]); Assert.Equal(4, result[1, 0]); Assert.Equal(2, result[1, 1]); }

    }
}
