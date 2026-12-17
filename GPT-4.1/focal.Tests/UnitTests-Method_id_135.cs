using Xunit;

namespace focal.Tests
{
    public class Method_id_135Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMatrixDimensionReadsInputAndAssignsRowAndCol() { var stringInput = new System.IO.StringReader("5\n7\n"); System.Console.SetIn(stringInput); int row = 0, col = 0; Method_id_135.matrixDimension(ref row, ref col, 1); Assert.Equal(5, row); Assert.Equal(7, col); }
[Fact] public void TestMatrixDimensionWithNegativeInput() { var stringInput = new System.IO.StringReader("-2\n-4\n"); System.Console.SetIn(stringInput); int row = 0, col = 0; Method_id_135.matrixDimension(ref row, ref col, 2); Assert.Equal(-2, row); Assert.Equal(-4, col); }
[Fact] public void TestMatrixDimensionWithZeroInput() { var stringInput = new System.IO.StringReader("0\n0\n"); System.Console.SetIn(stringInput); int row = 100, col = 100; Method_id_135.matrixDimension(ref row, ref col, 3); Assert.Equal(0, row); Assert.Equal(0, col); }
[Fact] public void TestMatrixDimensionWithNonNumericInputThrowsFormatException() { var stringInput = new System.IO.StringReader("abc\ndef\n"); System.Console.SetIn(stringInput); int row = 0, col = 0; Assert.Throws<System.FormatException>(() => Method_id_135.matrixDimension(ref row, ref col, 4)); }

    }
}
