using Xunit;

namespace focal.Tests
{
    public class Method_id_472Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestZeroRowsReturnsEmptyMatrix() { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader(System.String.Empty)); var method = new Method_id_472(); var result = method.GenerateCoordinates(0); Assert.Equal(0, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); } finally { System.Console.SetIn(originalInput); } }
[Fact] internal void TestSingleRowParsesBothCoordinates() { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("12 -7\n")); var method = new Method_id_472(); var result = method.GenerateCoordinates(1); Assert.Equal(1, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(12, result[0, 0]); Assert.Equal(-7, result[0, 1]); } finally { System.Console.SetIn(originalInput); } }
[Fact] internal void TestMultipleRowsParsesEveryCoordinate() { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("1 2\n-3 4\n2147483647 -2147483648\n")); var method = new Method_id_472(); var result = method.GenerateCoordinates(3); Assert.Equal(3, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(1, result[0, 0]); Assert.Equal(2, result[0, 1]); Assert.Equal(-3, result[1, 0]); Assert.Equal(4, result[1, 1]); Assert.Equal(2147483647, result[2, 0]); Assert.Equal(-2147483648, result[2, 1]); } finally { System.Console.SetIn(originalInput); } }
[Fact] internal void TestExtraTokensAreIgnored() { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("8 9 10\n")); var method = new Method_id_472(); var result = method.GenerateCoordinates(1); Assert.Equal(8, result[0, 0]); Assert.Equal(9, result[0, 1]); } finally { System.Console.SetIn(originalInput); } }
[Fact] internal void TestNegativeRowThrowsOverflowException() { var method = new Method_id_472(); Assert.Throws<System.OverflowException>(() => method.GenerateCoordinates(-1)); }
[Fact] internal void TestNonNumericCoordinateThrowsFormatException() { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("notANumber 2\n")); var method = new Method_id_472(); Assert.Throws<System.FormatException>(() => method.GenerateCoordinates(1)); } finally { System.Console.SetIn(originalInput); } }
[Fact] internal void TestMissingSecondCoordinateThrowsIndexOutOfRangeException() { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("42\n")); var method = new Method_id_472(); Assert.Throws<System.IndexOutOfRangeException>(() => method.GenerateCoordinates(1)); } finally { System.Console.SetIn(originalInput); } }
[Fact] internal void TestEndOfInputThrowsNullReferenceException() { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader(System.String.Empty)); var method = new Method_id_472(); Assert.Throws<System.NullReferenceException>(() => method.GenerateCoordinates(1)); } finally { System.Console.SetIn(originalInput); } }

    }
}
