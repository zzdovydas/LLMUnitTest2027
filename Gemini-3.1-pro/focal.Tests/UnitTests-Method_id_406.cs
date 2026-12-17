using Xunit;

namespace focal.Tests
{
    public class Method_id_406Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void PrintMatrixEmptyStringsWorks()
{
    int[,] matrix = new int[,] { { 5 } };
    string a = "";
    string b = "";
    System.Text.StringBuilder sb = new System.Text.StringBuilder();

    Method_id_406.PrintMatrix(matrix, a, b, sb);

    Assert.Equal("   -   -   -   5", sb.ToString());
}
[Fact]
public void PrintMatrixNonEmptyStringsWorks()
{
    int[,] matrix = new int[,] { { 1, 2 }, { 3, 4 } };
    string a = "A";
    string b = "B";
    System.Text.StringBuilder sb = new System.Text.StringBuilder();

    Method_id_406.PrintMatrix(matrix, a, b, sb);

    Assert.Equal("   -   -   A   -   1   2   B   3   4", sb.ToString());
}
[Fact]
public void PrintMatrixLongerStringsWorks()
{
    int[,] matrix = new int[,] { { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 } };
    string a = "XY";
    string b = "ZW";
    System.Text.StringBuilder sb = new System.Text.StringBuilder();

    Method_id_406.PrintMatrix(matrix, a, b, sb);

    string expected = "   -   -   X   Y   -   0   1   2   Z   3   4   5   W   6   7   8";
    Assert.Equal(expected, sb.ToString());
}

    }
}
