using Xunit;

namespace focal.Tests
{
    public class Method_id_483Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRowConstraintExceededReturnsEmpty() { var instance = new Method_id_483(); var strMatrix = new string[,] { { "a", "b" }, { "c", "d" } }; var find = new string[,] { { "x", "y" } }; var result = instance.ConstrctionPatterStr(strMatrix, find, 2, 0); Assert.Equal("", result); }
[Fact] public void TestColumnConstraintExceededReturnsEmpty() { var instance = new Method_id_483(); var strMatrix = new string[,] { { "a", "b" }, { "c", "d" } }; var find = new string[,] { { "x", "y" } }; var result = instance.ConstrctionPatterStr(strMatrix, find, 0, 1); Assert.Equal("", result); }
[Fact] public void TestValidPatternAtOriginReturnsConcatenatedValues() { var instance = new Method_id_483(); var strMatrix = new string[,] { { "a", "b", "c" }, { "d", "e", "f" }, { "g", "h", "i" } }; var find = new string[,] { { "x", "y" }, { "z", "w" } }; var result = instance.ConstrctionPatterStr(strMatrix, find, 0, 0); Assert.Equal("abde", result); }
[Fact] public void TestValidPatternAtOffsetReturnsConcatenatedValues() { var instance = new Method_id_483(); var strMatrix = new string[,] { { "a", "b", "c" }, { "d", "e", "f" }, { "g", "h", "i" } }; var find = new string[,] { { "x", "y" }, { "z", "w" } }; var result = instance.ConstrctionPatterStr(strMatrix, find, 1, 1); Assert.Equal("efhi", result); }
[Fact] public void TestPatternSameSizeAsMatrixReturnsAllValues() { var instance = new Method_id_483(); var strMatrix = new string[,] { { "a", "b" }, { "c", "d" } }; var find = new string[,] { { "x", "y" }, { "z", "w" } }; var result = instance.ConstrctionPatterStr(strMatrix, find, 0, 0); Assert.Equal("abcd", result); }
[Fact] public void TestSingleCellPatternReturnsSingleValue() { var instance = new Method_id_483(); var strMatrix = new string[,] { { "a", "b" }, { "c", "d" } }; var find = new string[,] { { "x" } }; var result = instance.ConstrctionPatterStr(strMatrix, find, 1, 0); Assert.Equal("c", result); }
[Fact] public void TestBothConstraintsExceededReturnsEmpty() { var instance = new Method_id_483(); var strMatrix = new string[,] { { "a" } }; var find = new string[,] { { "x", "y" }, { "z", "w" } }; var result = instance.ConstrctionPatterStr(strMatrix, find, 0, 0); Assert.Equal("", result); }

    }
}
