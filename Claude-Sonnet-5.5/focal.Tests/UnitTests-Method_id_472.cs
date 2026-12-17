using Xunit;

namespace focal.Tests
{
    public class Method_id_472Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroRowsReturnsEmptyArray() { var instance = new Method_id_472(); var originalIn = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("")); int[,] result = instance.GenerateCoordinates(0); Assert.Equal(0, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); } finally { System.Console.SetIn(originalIn); } }
[Fact] public void TestSingleRowParsesCoordinates() { var instance = new Method_id_472(); var originalIn = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("3 4")); int[,] result = instance.GenerateCoordinates(1); Assert.Equal(1, result.GetLength(0)); Assert.Equal(3, result[0, 0]); Assert.Equal(4, result[0, 1]); } finally { System.Console.SetIn(originalIn); } }
[Fact] public void TestMultipleRowsParsesAllCoordinates() { var instance = new Method_id_472(); var originalIn = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("1 2\n3 4\n5 6")); int[,] result = instance.GenerateCoordinates(3); Assert.Equal(3, result.GetLength(0)); Assert.Equal(1, result[0, 0]); Assert.Equal(2, result[0, 1]); Assert.Equal(3, result[1, 0]); Assert.Equal(4, result[1, 1]); Assert.Equal(5, result[2, 0]); Assert.Equal(6, result[2, 1]); } finally { System.Console.SetIn(originalIn); } }
[Fact] public void TestNegativeNumbersParsedCorrectly() { var instance = new Method_id_472(); var originalIn = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("-1 -2\n0 -5")); int[,] result = instance.GenerateCoordinates(2); Assert.Equal(-1, result[0, 0]); Assert.Equal(-2, result[0, 1]); Assert.Equal(0, result[1, 0]); Assert.Equal(-5, result[1, 1]); } finally { System.Console.SetIn(originalIn); } }
[Fact] public void TestInvalidNumberThrowsFormatException() { var instance = new Method_id_472(); var originalIn = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("a b")); Assert.Throws<FormatException>(() => instance.GenerateCoordinates(1)); } finally { System.Console.SetIn(originalIn); } }
[Fact] public void TestMissingSecondCoordinateThrowsIndexOutOfRangeException() { var instance = new Method_id_472(); var originalIn = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("7")); Assert.Throws<IndexOutOfRangeException>(() => instance.GenerateCoordinates(1)); } finally { System.Console.SetIn(originalIn); } }
[Fact] public void TestNoInputThrowsNullReferenceException() { var instance = new Method_id_472(); var originalIn = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("")); Assert.Throws<NullReferenceException>(() => instance.GenerateCoordinates(1)); } finally { System.Console.SetIn(originalIn); } }
[Fact] public void TestNegativeRowThrowsOverflowException() { var instance = new Method_id_472(); Assert.Throws<OverflowException>(() => instance.GenerateCoordinates(-1)); }

    }
}
