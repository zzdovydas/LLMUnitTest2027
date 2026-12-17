using Xunit;

namespace focal.Tests
{
    public class Method_id_480Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GenerateGridWithEmptyStringReturnsEmptyGrid() { var instance = new Method_id_480(); string[,] result = instance.GenerateGrid("", 2, 3); Assert.Equal(2, result.GetLength(0)); Assert.Equal(3, result.GetLength(1)); Assert.All(result, item => Assert.Null(item)); }
[Fact] public void GenerateGridWithStringFillsGridCorrectly() { var instance = new Method_id_480(); string input = "ABCDE"; string[,] result = instance.GenerateGrid(input, 2, 3); Assert.Equal("A", result[0, 0]); Assert.Equal("B", result[0, 1]); Assert.Equal("C", result[0, 2]); Assert.Equal("D", result[1, 0]); Assert.Equal("E", result[1, 1]); Assert.Null(result[1, 2]); }
[Fact] public void GenerateGridStringLongerThanGridTruncates() { var instance = new Method_id_480(); string input = "ABCDEFGH"; string[,] result = instance.GenerateGrid(input, 2, 3); Assert.Equal("A", result[0, 0]); Assert.Equal("B", result[0, 1]); Assert.Equal("C", result[0, 2]); Assert.Equal("D", result[1, 0]); Assert.Equal("E", result[1, 1]); Assert.Equal("F", result[1, 2]); }
[Fact] public void GenerateGridZeroRowsReturnsEmpty() { var instance = new Method_id_480(); string[,] result = instance.GenerateGrid("XYZ", 0, 2); Assert.Equal(0, result.GetLength(0)); }
[Fact] public void GenerateGridZeroColumnsReturnsEmpty() { var instance = new Method_id_480(); string[,] result = instance.GenerateGrid("XYZ", 2, 0); Assert.Equal(0, result.GetLength(1)); }

    }
}
