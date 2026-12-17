using Xunit;

namespace focal.Tests
{
    public class Method_id_135Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMatrixDimensionValidInputUpdatesRowAndCol() { var originalIn = Console.In; var originalOut = Console.Out; try { int row = 0; int col = 0; using (var stringReader = new System.IO.StringReader("3" + Environment.NewLine + "4" + Environment.NewLine)) { using (var stringWriter = new System.IO.StringWriter()) { Console.SetIn(stringReader); Console.SetOut(stringWriter); Method_id_135.matrixDimension(ref row, ref col, 1); Assert.Equal(3, row); Assert.Equal(4, col); var output = stringWriter.ToString(); Assert.Contains("Enter the number of Rows for Matrix1", output); Assert.Contains("Enter the number of Columns for Matrix1", output); } } } finally { Console.SetIn(originalIn); Console.SetOut(originalOut); } }
[Fact] public void TestMatrixDimensionInvalidInputThrowsFormatException() { var originalIn = Console.In; try { int row = 0; int col = 0; using (var stringReader = new System.IO.StringReader("abc" + Environment.NewLine + "4" + Environment.NewLine)) { Console.SetIn(stringReader); Assert.Throws<FormatException>(() => Method_id_135.matrixDimension(ref row, ref col, 2)); } } finally { Console.SetIn(originalIn); } }
[Fact] public void TestMatrixDimensionOverflowInputThrowsOverflowException() { var originalIn = Console.In; try { int row = 0; int col = 0; using (var stringReader = new System.IO.StringReader("100000" + Environment.NewLine + "4" + Environment.NewLine)) { Console.SetIn(stringReader); Assert.Throws<OverflowException>(() => Method_id_135.matrixDimension(ref row, ref col, 3)); } } finally { Console.SetIn(originalIn); } }

    }
}
