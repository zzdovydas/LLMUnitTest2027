using Xunit;

namespace focal.Tests
{
    public class Method_id_509Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestSquareMatricesReturnExpectedProduct() { var target = new Method_id_509(); var first = new System.Numerics.BigInteger[,] { { 1, 2 }, { 3, 4 } }; var second = new System.Numerics.BigInteger[,] { { 5, 6 }, { 7, 8 } }; var result = target.BigMulMatrix(first, second, -123); Assert.Equal(19, result[0, 0]); Assert.Equal(22, result[0, 1]); Assert.Equal(43, result[1, 0]); Assert.Equal(50, result[1, 1]); }
[Fact] void TestOneByOneMatricesSupportLargeNegativeValues() { var target = new Method_id_509(); var value = System.Numerics.BigInteger.Parse("100000000000000000000"); var first = new System.Numerics.BigInteger[,] { { value } }; var second = new System.Numerics.BigInteger[,] { { -3 } }; var result = target.BigMulMatrix(first, second, 999); Assert.Equal(System.Numerics.BigInteger.Parse("-300000000000000000000"), result[0, 0]); }
[Fact] void TestZeroSharedDimensionReturnsZeroMatrix() { var target = new Method_id_509(); var first = new System.Numerics.BigInteger[2, 0]; var second = new System.Numerics.BigInteger[0, 3]; var result = target.BigMulMatrix(first, second, 7); Assert.Equal(2, result.GetLength(0)); Assert.Equal(3, result.GetLength(1)); Assert.Equal(System.Numerics.BigInteger.Zero, result[0, 0]); Assert.Equal(System.Numerics.BigInteger.Zero, result[0, 1]); Assert.Equal(System.Numerics.BigInteger.Zero, result[0, 2]); Assert.Equal(System.Numerics.BigInteger.Zero, result[1, 0]); Assert.Equal(System.Numerics.BigInteger.Zero, result[1, 1]); Assert.Equal(System.Numerics.BigInteger.Zero, result[1, 2]); }
[Fact] void TestZeroColumnSecondMatrixReturnsMatrixWithZeroColumns() { var target = new Method_id_509(); var first = new System.Numerics.BigInteger[2, 2]; var second = new System.Numerics.BigInteger[2, 0]; var result = target.BigMulMatrix(first, second, 0); Assert.Equal(2, result.GetLength(0)); Assert.Equal(0, result.GetLength(1)); }
[Fact] void TestZeroRowFirstMatrixReturnsMatrixWithZeroRows() { var target = new Method_id_509(); var first = new System.Numerics.BigInteger[0, 2]; var second = new System.Numerics.BigInteger[,] { { 1, 2 }, { 3, 4 } }; var result = target.BigMulMatrix(first, second, 5); Assert.Equal(0, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); }
[Fact] void TestCompletelyEmptyMatricesReturnEmptyMatrix() { var target = new Method_id_509(); var first = new System.Numerics.BigInteger[0, 0]; var second = new System.Numerics.BigInteger[0, 0]; var result = target.BigMulMatrix(first, second, 0); Assert.Equal(0, result.GetLength(0)); Assert.Equal(0, result.GetLength(1)); }
[Fact] void TestNullFirstMatrixThrowsNullReferenceException() { var target = new Method_id_509(); System.Numerics.BigInteger[,] first = null; var second = new System.Numerics.BigInteger[,] { { 1 } }; Assert.Throws<System.NullReferenceException>(() => target.BigMulMatrix(first, second, 0)); }
[Fact] void TestNullSecondMatrixThrowsNullReferenceException() { var target = new Method_id_509(); var first = new System.Numerics.BigInteger[,] { { 1 } }; System.Numerics.BigInteger[,] second = null; Assert.Throws<System.NullReferenceException>(() => target.BigMulMatrix(first, second, 0)); }

    }
}
