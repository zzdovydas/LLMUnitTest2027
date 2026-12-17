using Xunit;

namespace focal.Tests
{
    public class Method_id_406Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMatrixAndStringsWithZeroLength() { var sb = new StringBuilder(); var matrix = new int[1, 1] { { 42 } }; Method_id_406.PrintMatrix(matrix, "", "", sb); var output = sb.ToString(); Assert.Contains("42", output); }
[Fact] public void TestMatrixAndFirstStringNonEmptySecondStringEmpty() { var sb = new StringBuilder(); var matrix = new int[1, 3] { { 1, 2, 3 } }; Method_id_406.PrintMatrix(matrix, "ab", "", sb); var output = sb.ToString(); Assert.Contains("a", output); Assert.Contains("b", output); Assert.Contains("1", output); Assert.Contains("2", output); Assert.Contains("3", output); }
[Fact] public void TestMatrixAndSecondStringNonEmptyFirstStringEmpty() { var sb = new StringBuilder(); var matrix = new int[3, 1] { { 4 }, { 5 }, { 6 } }; Method_id_406.PrintMatrix(matrix, "", "xy", sb); var output = sb.ToString(); Assert.Contains("x", output); Assert.Contains("y", output); Assert.Contains("4", output); Assert.Contains("5", output); Assert.Contains("6", output); }
[Fact] public void TestMatrixAndStringsBothNonEmpty() { var sb = new StringBuilder(); var matrix = new int[2, 2] { { 7, 8 }, { 9, 10 } }; Method_id_406.PrintMatrix(matrix, "A", "B", sb); var output = sb.ToString(); Assert.Contains("A", output); Assert.Contains("B", output); Assert.Contains("7", output); Assert.Contains("8", output); Assert.Contains("9", output); Assert.Contains("10", output); }
[Fact] public void TestMatrixWithLargerDimensions() { var sb = new StringBuilder(); var matrix = new int[3, 4] { { 1, 2, 3, 4 }, { 5, 6, 7, 8 }, { 9, 10, 11, 12 } }; Method_id_406.PrintMatrix(matrix, "xyz", "lm", sb); var output = sb.ToString(); Assert.Contains("x", output); Assert.Contains("y", output); Assert.Contains("z", output); Assert.Contains("l", output); Assert.Contains("m", output); Assert.Contains("11", output); }

    }
}
