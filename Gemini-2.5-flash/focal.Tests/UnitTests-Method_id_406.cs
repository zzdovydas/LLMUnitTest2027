using Xunit;

namespace focal.Tests
{
    public class Method_id_406Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPrintMatrixNullStringBuilderThrowsNullReferenceException() { int[,] matrix = new int[1, 1]; string a = ""; string b = ""; System.Text.StringBuilder sb = null; Assert.Throws<System.NullReferenceException>(() => Method_id_406.PrintMatrix(matrix, a, b, sb)); }
[Fact] public void TestPrintMatrixNullStringAThrowsNullReferenceException() { int[,] matrix = new int[1, 1]; string a = null; string b = ""; System.Text.StringBuilder sb = new System.Text.StringBuilder(); Assert.Throws<System.NullReferenceException>(() => Method_id_406.PrintMatrix(matrix, a, b, sb)); }
[Fact] public void TestPrintMatrixNullStringBThrowsNullReferenceException() { int[,] matrix = new int[1, 1]; string a = ""; string b = null; System.Text.StringBuilder sb = new System.Text.StringBuilder(); Assert.Throws<System.NullReferenceException>(() => Method_id_406.PrintMatrix(matrix, a, b, sb)); }
[Fact] public void TestPrintMatrixEmptyStringsAB() { int[,] matrix = new int[1, 1]; string a = ""; string b = ""; System.Text.StringBuilder sb = new System.Text.StringBuilder(); string expected = "   -   -   -   0"; Method_id_406.PrintMatrix(matrix, a, b, sb); Assert.Equal(expected, sb.ToString()); }
[Fact] public void TestPrintMatrixNonEmptyAEmptyB() { int[,] matrix = new int[1, 2] { { 10, 20 } }; string a = "X"; string b = ""; System.Text.StringBuilder sb = new System.Text.StringBuilder(); string expected = "   -   -   X   -  10  20"; Method_id_406.PrintMatrix(matrix, a, b, sb); Assert.Equal(expected, sb.ToString()); }
[Fact] public void TestPrintMatrixEmptyANonEmptyB() { int[,] matrix = new int[2, 1] { { 10 }, { 20 } }; string a = ""; string b = "Y"; System.Text.StringBuilder sb = new System.Text.StringBuilder(); string expected = "   -   -   -  10   Y  20"; Method_id_406.PrintMatrix(matrix, a, b, sb); Assert.Equal(expected, sb.ToString()); }
[Fact] public void TestPrintMatrixNonEmptyAB() { int[,] matrix = new int[,] { { 10, 20 }, { 30, 40 } }; string a = "A"; string b = "B"; System.Text.StringBuilder sb = new System.Text.StringBuilder(); string expected = "   -   -   A   -  10  20   B  30  40"; Method_id_406.PrintMatrix(matrix, a, b, sb); Assert.Equal(expected, sb.ToString()); }
[Fact] public void TestPrintMatrixLargerInputs() { int[,] matrix = new int[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } }; string a = "AB"; string b = "CD"; System.Text.StringBuilder sb = new System.Text.StringBuilder(); string expected = "   -   -   A   B   -   1   2   3   C   4   5   6   D   7   8   9"; Method_id_406.PrintMatrix(matrix, a, b, sb); Assert.Equal(expected, sb.ToString()); }
[Fact] public void TestPrintMatrixMismatchMatrixDimensionThrowsIndexOutOfRangeException() { int[,] matrix = new int[1, 1]; string a = "A"; string b = "B"; System.Text.StringBuilder sb = new System.Text.StringBuilder(); Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_406.PrintMatrix(matrix, a, b, sb)); }

    }
}
