using Xunit;

namespace focal.Tests
{
    public class Method_id_480Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestFillsGridRowByRow()
{
    var sut = new Method_id_480();
    var actual = sut.GenerateGrid("abcdef", 2, 3);
    Assert.Equal(2, actual.GetLength(0));
    Assert.Equal(3, actual.GetLength(1));
    Assert.Equal("a", actual[0, 0]);
    Assert.Equal("b", actual[0, 1]);
    Assert.Equal("c", actual[0, 2]);
    Assert.Equal("d", actual[1, 0]);
    Assert.Equal("e", actual[1, 1]);
    Assert.Equal("f", actual[1, 2]);
}
[Fact]
void TestShortInputLeavesRemainingCellsNull()
{
    var sut = new Method_id_480();
    var actual = sut.GenerateGrid("ab", 2, 2);
    Assert.Equal("a", actual[0, 0]);
    Assert.Equal("b", actual[0, 1]);
    Assert.Null(actual[1, 0]);
    Assert.Null(actual[1, 1]);
}
[Fact]
void TestEmptyInputReturnsGridWithNullCells()
{
    var sut = new Method_id_480();
    var actual = sut.GenerateGrid(string.Empty, 2, 2);
    Assert.Equal(2, actual.GetLength(0));
    Assert.Equal(2, actual.GetLength(1));
    Assert.Null(actual[0, 0]);
    Assert.Null(actual[0, 1]);
    Assert.Null(actual[1, 0]);
    Assert.Null(actual[1, 1]);
}
[Fact]
void TestLongInputIsTruncatedToGridCapacity()
{
    var sut = new Method_id_480();
    var actual = sut.GenerateGrid("abcde", 1, 2);
    Assert.Equal(1, actual.GetLength(0));
    Assert.Equal(2, actual.GetLength(1));
    Assert.Equal("a", actual[0, 0]);
    Assert.Equal("b", actual[0, 1]);
}
[Fact]
void TestZeroRowsReturnsEmptyGrid()
{
    var sut = new Method_id_480();
    var actual = sut.GenerateGrid("abc", 0, 3);
    Assert.Equal(0, actual.GetLength(0));
    Assert.Equal(3, actual.GetLength(1));
}
[Fact]
void TestZeroColumnsReturnsEmptyGrid()
{
    var sut = new Method_id_480();
    var actual = sut.GenerateGrid("abc", 3, 0);
    Assert.Equal(3, actual.GetLength(0));
    Assert.Equal(0, actual.GetLength(1));
}
[Fact]
void TestNullInputThrowsNullReferenceException()
{
    var sut = new Method_id_480();
    Assert.Throws<System.NullReferenceException>(() => sut.GenerateGrid(null, 1, 1));
}
[Fact]
void TestNullInputWithZeroRowsReturnsEmptyGrid()
{
    var sut = new Method_id_480();
    var actual = sut.GenerateGrid(null, 0, 2);
    Assert.Equal(0, actual.GetLength(0));
    Assert.Equal(2, actual.GetLength(1));
}
[Theory]
[InlineData(-1, 1)]
[InlineData(1, -1)]
void TestNegativeDimensionsThrowOverflowException(int row, int column)
{
    var sut = new Method_id_480();
    Assert.Throws<System.OverflowException>(() => sut.GenerateGrid("a", row, column));
}

    }
}
