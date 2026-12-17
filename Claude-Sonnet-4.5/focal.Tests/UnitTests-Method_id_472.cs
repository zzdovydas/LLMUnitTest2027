using Xunit;

namespace focal.Tests
{
    public class Method_id_472Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestGenerateCoordinatesWithValidInput() { var method = new Method_id_472(); var input = new System.IO.StringReader("1 2\n3 4\n5 6\n"); System.Console.SetIn(input); var result = method.GenerateCoordinates(3); Assert.Equal(1, result[0, 0]); Assert.Equal(2, result[0, 1]); Assert.Equal(3, result[1, 0]); Assert.Equal(4, result[1, 1]); Assert.Equal(5, result[2, 0]); Assert.Equal(6, result[2, 1]); }
[Fact] internal void TestGenerateCoordinatesWithSingleRow() { var method = new Method_id_472(); var input = new System.IO.StringReader("10 20\n"); System.Console.SetIn(input); var result = method.GenerateCoordinates(1); Assert.Equal(10, result[0, 0]); Assert.Equal(20, result[0, 1]); }
[Fact] internal void TestGenerateCoordinatesWithZeroRows() { var method = new Method_id_472(); var input = new System.IO.StringReader(""); System.Console.SetIn(input); var result = method.GenerateCoordinates(0); Assert.Equal(0, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); }
[Fact] internal void TestGenerateCoordinatesWithNegativeNumbers() { var method = new Method_id_472(); var input = new System.IO.StringReader("-1 -2\n-3 -4\n"); System.Console.SetIn(input); var result = method.GenerateCoordinates(2); Assert.Equal(-1, result[0, 0]); Assert.Equal(-2, result[0, 1]); Assert.Equal(-3, result[1, 0]); Assert.Equal(-4, result[1, 1]); }
[Fact] internal void TestGenerateCoordinatesWithLargeNumbers() { var method = new Method_id_472(); var input = new System.IO.StringReader("2147483647 2147483646\n"); System.Console.SetIn(input); var result = method.GenerateCoordinates(1); Assert.Equal(2147483647, result[0, 0]); Assert.Equal(2147483646, result[0, 1]); }
[Fact] internal void TestGenerateCoordinatesWithMultipleSpaces() { var method = new Method_id_472(); var input = new System.IO.StringReader("1   2\n"); System.Console.SetIn(input); var result = method.GenerateCoordinates(1); Assert.Equal(1, result[0, 0]); Assert.Equal(2, result[0, 1]); }

    }
}
