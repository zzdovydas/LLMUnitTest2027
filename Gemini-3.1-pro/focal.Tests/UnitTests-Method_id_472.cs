using Xunit;

namespace focal.Tests
{
    public class Method_id_472Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGenerateCoordinatesWithZeroRowsReturnsEmptyArray() { var obj = new Method_id_472(); var result = obj.GenerateCoordinates(0); Assert.Equal(0, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); }
[Fact] public void TestGenerateCoordinatesWithOneRowReadsConsoleAndReturnsArray() { var obj = new Method_id_472(); var originalIn = System.Console.In; try { using (var reader = new System.IO.StringReader("10 20")) { System.Console.SetIn(reader); var result = obj.GenerateCoordinates(1); Assert.Equal(1, result.GetLength(0)); Assert.Equal(10, result[0, 0]); Assert.Equal(20, result[0, 1]); } } finally { System.Console.SetIn(originalIn); } }
[Fact] public void TestGenerateCoordinatesWithMultipleRowsReadsConsoleAndReturnsArray() { var obj = new Method_id_472(); var originalIn = System.Console.In; try { string input = "1 2" + System.Environment.NewLine + "3 4"; using (var reader = new System.IO.StringReader(input)) { System.Console.SetIn(reader); var result = obj.GenerateCoordinates(2); Assert.Equal(2, result.GetLength(0)); Assert.Equal(1, result[0, 0]); Assert.Equal(2, result[0, 1]); Assert.Equal(3, result[1, 0]); Assert.Equal(4, result[1, 1]); } } finally { System.Console.SetIn(originalIn); } }
[Fact] public void TestGenerateCoordinatesWithInvalidInputThrowsFormatException() { var obj = new Method_id_472(); var originalIn = System.Console.In; try { using (var reader = new System.IO.StringReader("invalid input")) { System.Console.SetIn(reader); Assert.Throws<System.FormatException>(() => obj.GenerateCoordinates(1)); } } finally { System.Console.SetIn(originalIn); } }
[Fact] public void TestGenerateCoordinatesWithEndOfStreamThrowsNullReferenceException() { var obj = new Method_id_472(); var originalIn = System.Console.In; try { using (var reader = new System.IO.StringReader("")) { System.Console.SetIn(reader); Assert.Throws<System.NullReferenceException>(() => obj.GenerateCoordinates(1)); } } finally { System.Console.SetIn(originalIn); } }
[Fact] public void TestGenerateCoordinatesWithInsufficientInputThrowsIndexOutOfRangeException() { var obj = new Method_id_472(); var originalIn = System.Console.In; try { using (var reader = new System.IO.StringReader("1")) { System.Console.SetIn(reader); Assert.Throws<System.IndexOutOfRangeException>(() => obj.GenerateCoordinates(1)); } } finally { System.Console.SetIn(originalIn); } }

    }
}
