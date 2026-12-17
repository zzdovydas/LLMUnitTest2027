using Xunit;

namespace focal.Tests
{
    public class Method_id_406Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPrintMatrixTypicalInputProducesExpectedOutput() { var sb = new StringBuilder(); int[,] matrix = new int[,] { { 0, 1, 2 }, { 1, 0, 1 } }; Method_id_406.PrintMatrix(matrix, "ab", "c", sb); Assert.Equal("   -   -   a   b   -   0   1   2   c   1   0   1", sb.ToString()); }
[Fact] public void TestPrintMatrixEmptyStringsProducesHeaderAndSingleCell() { var sb = new StringBuilder(); int[,] matrix = new int[,] { { 5 } }; Method_id_406.PrintMatrix(matrix, "", "", sb); Assert.Equal("   -   -   -   5", sb.ToString()); }
[Fact] public void TestPrintMatrixEmptyFirstStringNonEmptySecondString() { var sb = new StringBuilder(); int[,] matrix = new int[,] { { 0 }, { 1 } }; Method_id_406.PrintMatrix(matrix, "", "x", sb); Assert.Equal("   -   -   -   0   x   1", sb.ToString()); }
[Fact] public void TestPrintMatrixNonEmptyFirstStringEmptySecondString() { var sb = new StringBuilder(); int[,] matrix = new int[,] { { 0, 1 } }; Method_id_406.PrintMatrix(matrix, "a", "", sb); Assert.Equal("   -   -   a   -   0   1", sb.ToString()); }
[Fact] public void TestPrintMatrixWideAndNegativeNumbersFormatting() { var sb = new StringBuilder(); int[,] matrix = new int[,] { { 12345, -1 }, { 10, 100 } }; Method_id_406.PrintMatrix(matrix, "a", "b", sb); Assert.Equal("   -   -   a   -12345  -1   b  10 100", sb.ToString()); }
[Fact] public void TestPrintMatrixAppendsToExistingStringBuilderContent() { var sb = new StringBuilder("X"); int[,] matrix = new int[,] { { 5 } }; Method_id_406.PrintMatrix(matrix, "", "", sb); Assert.Equal("X   -   -   -   5", sb.ToString()); }
[Fact] public void TestPrintMatrixNullStringBuilderThrowsNullReferenceException() { int[,] matrix = new int[,] { { 5 } }; Assert.Throws<NullReferenceException>(() => Method_id_406.PrintMatrix(matrix, "", "", null)); }
[Fact] public void TestPrintMatrixTooSmallMatrixThrowsIndexOutOfRangeException() { var sb = new StringBuilder(); int[,] matrix = new int[,] { { 0 } }; Assert.Throws<IndexOutOfRangeException>(() => Method_id_406.PrintMatrix(matrix, "ab", "c", sb)); }

    }
}
