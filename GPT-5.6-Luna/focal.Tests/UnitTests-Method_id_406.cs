using Xunit;

namespace focal.Tests
{
    public class Method_id_406Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void PrintMatrixWritesHeaderAndEveryMatrixValue() { var matrix = new int[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } }; var builder = new System.Text.StringBuilder(); Method_id_406.PrintMatrix(matrix, "ab", "xy", builder); Assert.Equal("   -   -   a   b   -   1   2   3   x   4   5   6   y   7   8   9", builder.ToString()); }
[Fact] public void PrintMatrixHandlesEmptyLabels() { var matrix = new int[,] { { 42 } }; var builder = new System.Text.StringBuilder(); Method_id_406.PrintMatrix(matrix, "", "", builder); Assert.Equal("   -   -   -  42", builder.ToString()); }
[Fact] public void PrintMatrixPreservesValuesOutsideTheColumnWidth() { var matrix = new int[,] { { -12, 12345 }, { -2147483648, 2147483647 } }; var builder = new System.Text.StringBuilder(); Method_id_406.PrintMatrix(matrix, "A", "B", builder); Assert.Equal("   -   -   A   - -1212345   B-21474836482147483647", builder.ToString()); }
[Fact] public void PrintMatrixThrowsForNullMatrix() { var builder = new System.Text.StringBuilder(); Assert.Throws<System.NullReferenceException>(() => Method_id_406.PrintMatrix(null, "", "", builder)); }
[Fact] public void PrintMatrixThrowsForNullFirstLabel() { var matrix = new int[,] { { 0 } }; var builder = new System.Text.StringBuilder(); Assert.Throws<System.NullReferenceException>(() => Method_id_406.PrintMatrix(matrix, null, "", builder)); }
[Fact] public void PrintMatrixThrowsForNullSecondLabel() { var matrix = new int[,] { { 0 } }; var builder = new System.Text.StringBuilder(); Assert.Throws<System.NullReferenceException>(() => Method_id_406.PrintMatrix(matrix, "", null, builder)); }
[Fact] public void PrintMatrixThrowsForNullBuilder() { var matrix = new int[,] { { 0 } }; Assert.Throws<System.NullReferenceException>(() => Method_id_406.PrintMatrix(matrix, "", "", null)); }

    }
}
