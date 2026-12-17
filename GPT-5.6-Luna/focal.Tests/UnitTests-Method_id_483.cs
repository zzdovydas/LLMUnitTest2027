using Xunit;

namespace focal.Tests
{
    public class Method_id_483Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestValidMatrixReturnsValuesInRowMajorOrder() { var method = new Method_id_483(); var strMatrix = new string[,] { { "a", "b", "c" }, { "d", "e", "f" }, { "g", "h", "i" } }; var find = new string[,] { { "x", "y" }, { "z", "w" } }; var pointerRow = 1; var pointerColumn = 0; var result = method.ConstrctionPatterStr(strMatrix, find, pointerRow, pointerColumn); Assert.Equal("defg", result); }
[Fact] void TestExactBoundaryMatchReturnsConcatenatedValues() { var method = new Method_id_483(); var strMatrix = new string[,] { { "a", "b" }, { "c", "d" } }; var find = new string[,] { { "x", "y" }, { "z", "w" } }; var pointerRow = 0; var pointerColumn = 0; var result = method.ConstrctionPatterStr(strMatrix, find, pointerRow, pointerColumn); Assert.Equal("abcd", result); }
[Fact] void TestRowConstraintBeyondMatrixReturnsEmptyString() { var method = new Method_id_483(); var strMatrix = new string[,] { { "a", "b" }, { "c", "d" } }; var find = new string[,] { { "x" }, { "y" }, { "z" } }; var pointerRow = 0; var pointerColumn = 0; var result = method.ConstrctionPatterStr(strMatrix, find, pointerRow, pointerColumn); Assert.Equal(string.Empty, result); }
[Fact] void TestColumnConstraintBeyondMatrixReturnsEmptyString() { var method = new Method_id_483(); var strMatrix = new string[,] { { "a", "b" }, { "c", "d" } }; var find = new string[,] { { "x", "y", "z" } }; var pointerRow = 0; var pointerColumn = 0; var result = method.ConstrctionPatterStr(strMatrix, find, pointerRow, pointerColumn); Assert.Equal(string.Empty, result); }
[Fact] void TestZeroRowPatternReturnsEmptyString() { var method = new Method_id_483(); var strMatrix = new string[,] { { "a", "b" }, { "c", "d" } }; var find = new string[0, 1]; var pointerRow = 0; var pointerColumn = 0; var result = method.ConstrctionPatterStr(strMatrix, find, pointerRow, pointerColumn); Assert.Equal(string.Empty, result); }
[Fact] void TestZeroColumnPatternReturnsEmptyString() { var method = new Method_id_483(); var strMatrix = new string[,] { { "a", "b" }, { "c", "d" } }; var find = new string[2, 0]; var pointerRow = 0; var pointerColumn = 0; var result = method.ConstrctionPatterStr(strMatrix, find, pointerRow, pointerColumn); Assert.Equal(string.Empty, result); }
[Fact] void TestNullMatrixElementIsConcatenatedAsEmptyText() { var method = new Method_id_483(); var strMatrix = new string[,] { { "a", null }, { "c", "d" } }; var find = new string[,] { { "x", "y" } }; var pointerRow = 0; var pointerColumn = 0; var result = method.ConstrctionPatterStr(strMatrix, find, pointerRow, pointerColumn); Assert.Equal("acd", result); }

    }
}
