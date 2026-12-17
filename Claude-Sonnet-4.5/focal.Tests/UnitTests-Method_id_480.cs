using Xunit;

namespace focal.Tests
{
    public class Method_id_480Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestGenerateGridWithExactStringLength() { Method_id_480 instance = new Method_id_480(); string input = "abcdef"; int row = 2; int column = 3; string[,] result = instance.GenerateGrid(input, row, column); Assert.Equal("a", result[0, 0]); Assert.Equal("b", result[0, 1]); Assert.Equal("c", result[0, 2]); Assert.Equal("d", result[1, 0]); Assert.Equal("e", result[1, 1]); Assert.Equal("f", result[1, 2]); }
[Fact] internal void TestGenerateGridWithStringLongerThanGrid() { Method_id_480 instance = new Method_id_480(); string input = "abcdefghijk"; int row = 2; int column = 3; string[,] result = instance.GenerateGrid(input, row, column); Assert.Equal("a", result[0, 0]); Assert.Equal("b", result[0, 1]); Assert.Equal("c", result[0, 2]); Assert.Equal("d", result[1, 0]); Assert.Equal("e", result[1, 1]); Assert.Equal("f", result[1, 2]); }
[Fact] internal void TestGenerateGridWithStringShorterThanGrid() { Method_id_480 instance = new Method_id_480(); string input = "abc"; int row = 2; int column = 3; string[,] result = instance.GenerateGrid(input, row, column); Assert.Equal("a", result[0, 0]); Assert.Equal("b", result[0, 1]); Assert.Equal("c", result[0, 2]); Assert.Null(result[1, 0]); Assert.Null(result[1, 1]); Assert.Null(result[1, 2]); }
[Fact] internal void TestGenerateGridWithEmptyString() { Method_id_480 instance = new Method_id_480(); string input = ""; int row = 2; int column = 2; string[,] result = instance.GenerateGrid(input, row, column); Assert.Null(result[0, 0]); Assert.Null(result[0, 1]); Assert.Null(result[1, 0]); Assert.Null(result[1, 1]); }
[Fact] internal void TestGenerateGridWithSingleCharacter() { Method_id_480 instance = new Method_id_480(); string input = "x"; int row = 1; int column = 1; string[,] result = instance.GenerateGrid(input, row, column); Assert.Equal("x", result[0, 0]); }
[Fact] internal void TestGenerateGridWithOneRowMultipleColumns() { Method_id_480 instance = new Method_id_480(); string input = "test"; int row = 1; int column = 4; string[,] result = instance.GenerateGrid(input, row, column); Assert.Equal("t", result[0, 0]); Assert.Equal("e", result[0, 1]); Assert.Equal("s", result[0, 2]); Assert.Equal("t", result[0, 3]); }
[Fact] internal void TestGenerateGridWithMultipleRowsOneColumn() { Method_id_480 instance = new Method_id_480(); string input = "test"; int row = 4; int column = 1; string[,] result = instance.GenerateGrid(input, row, column); Assert.Equal("t", result[0, 0]); Assert.Equal("e", result[1, 0]); Assert.Equal("s", result[2, 0]); Assert.Equal("t", result[3, 0]); }
[Fact] internal void TestGenerateGridWithZeroRowsOrColumns() { Method_id_480 instance = new Method_id_480(); string input = "test"; int row = 0; int column = 0; string[,] result = instance.GenerateGrid(input, row, column); Assert.Equal(0, result.GetLength(0)); Assert.Equal(0, result.GetLength(1)); }
[Fact] internal void TestGenerateGridGotoPathTriggered() { Method_id_480 instance = new Method_id_480(); string input = "ab"; int row = 3; int column = 3; string[,] result = instance.GenerateGrid(input, row, column); Assert.Equal("a", result[0, 0]); Assert.Equal("b", result[0, 1]); Assert.Null(result[0, 2]); Assert.Null(result[1, 0]); }
[Fact] internal void TestGenerateGridSpecialCharacters() { Method_id_480 instance = new Method_id_480(); string input = "@#$%"; int row = 2; int column = 2; string[,] result = instance.GenerateGrid(input, row, column); Assert.Equal("@", result[0, 0]); Assert.Equal("#", result[0, 1]); Assert.Equal("$", result[1, 0]); Assert.Equal("%", result[1, 1]); }

    }
}
