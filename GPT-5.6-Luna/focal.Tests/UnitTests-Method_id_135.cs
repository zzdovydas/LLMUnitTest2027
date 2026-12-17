using Xunit;

namespace focal.Tests
{
    public class Method_id_135Tests
    {
        // Generated tests will be inserted below.
        [Xunit.Fact] void MatrixDimensionReadsRowsAndColumns() { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("3\n4\n")); int row = 0; int col = 0; Method_id_135.matrixDimension(ref row, ref col, 2); Xunit.Assert.Equal(3, row); Xunit.Assert.Equal(4, col); } finally { System.Console.SetIn(originalInput); } }
[Xunit.Fact] void MatrixDimensionHandlesInt16BoundaryValues() { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("-32768\n32767\n")); int row = 0; int col = 0; Method_id_135.matrixDimension(ref row, ref col, 1); Xunit.Assert.Equal(-32768, row); Xunit.Assert.Equal(32767, col); } finally { System.Console.SetIn(originalInput); } }
[Xunit.Fact] void MatrixDimensionConvertsMissingInputToZero() { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader(System.String.Empty)); int row = 5; int col = 6; Method_id_135.matrixDimension(ref row, ref col, 3); Xunit.Assert.Equal(0, row); Xunit.Assert.Equal(0, col); } finally { System.Console.SetIn(originalInput); } }
[Xunit.Fact] void MatrixDimensionThrowsFormatExceptionForInvalidRow() { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("notANumber\n4\n")); int row = 9; int col = 8; Xunit.Assert.Throws<System.FormatException>(() => Method_id_135.matrixDimension(ref row, ref col, 4)); Xunit.Assert.Equal(9, row); Xunit.Assert.Equal(8, col); } finally { System.Console.SetIn(originalInput); } }
[Xunit.Fact] void MatrixDimensionThrowsFormatExceptionForInvalidColumn() { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("3\nnotANumber\n")); int row = 9; int col = 8; Xunit.Assert.Throws<System.FormatException>(() => Method_id_135.matrixDimension(ref row, ref col, 5)); Xunit.Assert.Equal(3, row); Xunit.Assert.Equal(8, col); } finally { System.Console.SetIn(originalInput); } }
[Xunit.Fact] void MatrixDimensionThrowsOverflowExceptionForOutOfRangeRow() { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("32768\n4\n")); int row = 9; int col = 8; Xunit.Assert.Throws<System.OverflowException>(() => Method_id_135.matrixDimension(ref row, ref col, 6)); Xunit.Assert.Equal(9, row); Xunit.Assert.Equal(8, col); } finally { System.Console.SetIn(originalInput); } }
[Xunit.Fact] void MatrixDimensionThrowsOverflowExceptionForOutOfRangeColumn() { var originalInput = System.Console.In; try { System.Console.SetIn(new System.IO.StringReader("3\n-32769\n")); int row = 9; int col = 8; Xunit.Assert.Throws<System.OverflowException>(() => Method_id_135.matrixDimension(ref row, ref col, 7)); Xunit.Assert.Equal(3, row); Xunit.Assert.Equal(8, col); } finally { System.Console.SetIn(originalInput); } }
[Xunit.Fact] void MatrixDimensionWritesMatrixPrompts() { var originalInput = System.Console.In; var originalOutput = System.Console.Out; try { System.Console.SetIn(new System.IO.StringReader("2\n3\n")); var output = new System.IO.StringWriter(); System.Console.SetOut(output); int row = 0; int col = 0; Method_id_135.matrixDimension(ref row, ref col, 8); Xunit.Assert.Equal("Enter the number of Rows for Matrix8\nEnter the number of Columns for Matrix8\n", output.ToString()); } finally { System.Console.SetIn(originalInput); System.Console.SetOut(originalOutput); } }

    }
}
