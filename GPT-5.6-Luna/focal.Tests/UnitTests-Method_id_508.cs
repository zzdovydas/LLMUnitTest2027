using Xunit;

namespace focal.Tests
{
    public class Method_id_508Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestOneByOneMatrixMultiplication()
{
    var sut = new Method_id_508();
    var a = new long[,] { { 7 } };
    var b = new long[,] { { 6 } };

    var result = sut.MulMatrix(a, b, 0);

    Assert.Equal(42L, result[0, 0]);
}
[Fact]
void TestTwoByTwoMatrixMultiplicationWithNegativeValues()
{
    var sut = new Method_id_508();
    var a = new long[,] { { 1, 2 }, { -3, 4 } };
    var b = new long[,] { { 5, -6 }, { 7, 8 } };

    var result = sut.MulMatrix(a, b, 123);

    Assert.Equal(19L, result[0, 0]);
    Assert.Equal(10L, result[0, 1]);
    Assert.Equal(13L, result[1, 0]);
    Assert.Equal(50L, result[1, 1]);
}
[Fact]
void TestZeroRowsReturnsMatrixWithZeroRows()
{
    var sut = new Method_id_508();
    var a = new long[0, 1];
    var b = new long[,] { { 9 } };

    var result = sut.MulMatrix(a, b, 0);

    Assert.Equal(0, result.GetLength(0));
    Assert.Equal(1, result.GetLength(1));
}
[Fact]
void TestZeroColumnsInRightMatrixReturnsMatrixWithZeroColumns()
{
    var sut = new Method_id_508();
    var a = new long[,] { { 9 } };
    var b = new long[1, 0];

    var result = sut.MulMatrix(a, b, 0);

    Assert.Equal(1, result.GetLength(0));
    Assert.Equal(0, result.GetLength(1));
}
[Fact]
void TestZeroInnerDimensionProducesZeroValues()
{
    var sut = new Method_id_508();
    var a = new long[1, 0];
    var b = new long[0, 2];

    var result = sut.MulMatrix(a, b, -9);

    Assert.Equal(1, result.GetLength(0));
    Assert.Equal(2, result.GetLength(1));
    Assert.Equal(0L, result[0, 0]);
    Assert.Equal(0L, result[0, 1]);
}
[Fact]
void TestNullLeftMatrixThrowsNullReferenceException()
{
    var sut = new Method_id_508();
    var b = new long[,] { { 1 } };

    Assert.Throws<NullReferenceException>(() => sut.MulMatrix(null, b, 0));
}
[Fact]
void TestNullRightMatrixThrowsNullReferenceException()
{
    var sut = new Method_id_508();
    var a = new long[,] { { 1 } };

    Assert.Throws<NullReferenceException>(() => sut.MulMatrix(a, null, 0));
}
[Fact]
void TestNonSquareRightMatrixWithMoreRowsThanColumnsThrowsIndexOutOfRangeException()
{
    var sut = new Method_id_508();
    var a = new long[,] { { 1, 2 } };
    var b = new long[,] { { 3 }, { 4 } };

    Assert.Throws<IndexOutOfRangeException>(() => sut.MulMatrix(a, b, 0));
}
[Fact]
void TestNonSquareRightMatrixWithMoreColumnsThanRowsThrowsIndexOutOfRangeException()
{
    var sut = new Method_id_508();
    var a = new long[,] { { 1 } };
    var b = new long[,] { { 2, 3 } };

    Assert.Throws<IndexOutOfRangeException>(() => sut.MulMatrix(a, b, 0));
}
[Fact]
void TestUnusedParameterDoesNotChangeResult()
{
    var sut = new Method_id_508();
    var a = new long[,] { { 2, 3 } };
    var b = new long[,] { { 4, 5 }, { 6, 7 } };

    var first = sut.MulMatrix(a, b, long.MinValue);
    var second = sut.MulMatrix(a, b, long.MaxValue);

    Assert.Equal(first, second);
    Assert.Equal(26L, first[0, 0]);
    Assert.Equal(31L, first[0, 1]);
}

    }
}
