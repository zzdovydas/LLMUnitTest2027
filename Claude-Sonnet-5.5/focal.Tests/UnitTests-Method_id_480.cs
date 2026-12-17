using Xunit;

namespace focal.Tests
{
    public class Method_id_480Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestStringFitsExactlyFillsGrid() { var obj = new Method_id_480(); var grid = obj.GenerateGrid("abcd", 2, 2); Assert.Equal("a", grid[0, 0]); Assert.Equal("b", grid[0, 1]); Assert.Equal("c", grid[1, 0]); Assert.Equal("d", grid[1, 1]); }
[Fact] public void TestShortStringLeavesRemainingCellsNull() { var obj = new Method_id_480(); var grid = obj.GenerateGrid("abc", 2, 3); Assert.Equal("a", grid[0, 0]); Assert.Equal("b", grid[0, 1]); Assert.Equal("c", grid[0, 2]); Assert.Null(grid[1, 0]); Assert.Null(grid[1, 1]); Assert.Null(grid[1, 2]); }
[Fact] public void TestEmptyStringLeavesGridEmpty() { var obj = new Method_id_480(); var grid = obj.GenerateGrid("", 2, 2); Assert.Equal(2, grid.GetLength(0)); Assert.Equal(2, grid.GetLength(1)); Assert.Null(grid[0, 0]); Assert.Null(grid[0, 1]); Assert.Null(grid[1, 0]); Assert.Null(grid[1, 1]); }
[Fact] public void TestLongStringTruncatedToGridSize() { var obj = new Method_id_480(); var grid = obj.GenerateGrid("abcdef", 2, 2); Assert.Equal("a", grid[0, 0]); Assert.Equal("b", grid[0, 1]); Assert.Equal("c", grid[1, 0]); Assert.Equal("d", grid[1, 1]); }
[Fact] public void TestZeroRowsReturnsEmptyGrid() { var obj = new Method_id_480(); var grid = obj.GenerateGrid("abc", 0, 3); Assert.Equal(0, grid.GetLength(0)); Assert.Equal(3, grid.GetLength(1)); }
[Fact] public void TestZeroColumnsReturnsEmptyGrid() { var obj = new Method_id_480(); var grid = obj.GenerateGrid("abc", 3, 0); Assert.Equal(3, grid.GetLength(0)); Assert.Equal(0, grid.GetLength(1)); }
[Fact] public void TestNullStringThrowsNullReferenceException() { var obj = new Method_id_480(); Assert.Throws<NullReferenceException>(() => obj.GenerateGrid(null, 2, 2)); }
[Fact] public void TestNegativeRowThrowsOverflowException() { var obj = new Method_id_480(); Assert.Throws<OverflowException>(() => obj.GenerateGrid("abc", -1, 2)); }
[Fact] public void TestSingleCellGrid() { var obj = new Method_id_480(); var grid = obj.GenerateGrid("xyz", 1, 1); Assert.Equal("x", grid[0, 0]); }

    }
}
