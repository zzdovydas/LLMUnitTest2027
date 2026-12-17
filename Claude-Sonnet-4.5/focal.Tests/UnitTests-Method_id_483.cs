using Xunit;

namespace focal.Tests
{
    public class Method_id_483Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValidPatternWithinBounds() { var instance = new Method_id_483(); string[,] strMatrix = new string[,] {{"a","b","c"},{"d","e","f"},{"g","h","i"}}; string[,] find = new string[,] {{"x","y"},{"z","w"}}; string result = instance.ConstrctionPatterStr(strMatrix, find, 0, 0); Assert.Equal("abde", result); }
[Fact] public void TestPatternExceedsRowBoundary() { var instance = new Method_id_483(); string[,] strMatrix = new string[,] {{"a","b"},{"c","d"}}; string[,] find = new string[,] {{"x","y"},{"z","w"},{"m","n"}}; string result = instance.ConstrctionPatterStr(strMatrix, find, 0, 0); Assert.Equal("", result); }
[Fact] public void TestPatternExceedsColumnBoundary() { var instance = new Method_id_483(); string[,] strMatrix = new string[,] {{"a","b"},{"c","d"}}; string[,] find = new string[,] {{"x","y","z"}}; string result = instance.ConstrctionPatterStr(strMatrix, find, 0, 0); Assert.Equal("", result); }
[Fact] public void TestPatternExceedsBothBoundaries() { var instance = new Method_id_483(); string[,] strMatrix = new string[,] {{"a","b"},{"c","d"}}; string[,] find = new string[,] {{"x","y","z"},{"m","n","o"},{"p","q","r"}}; string result = instance.ConstrctionPatterStr(strMatrix, find, 0, 0); Assert.Equal("", result); }
[Fact] public void TestPointerAtBottomRightCorner() { var instance = new Method_id_483(); string[,] strMatrix = new string[,] {{"a","b","c"},{"d","e","f"},{"g","h","i"}}; string[,] find = new string[,] {{"x"}}; string result = instance.ConstrctionPatterStr(strMatrix, find, 2, 2); Assert.Equal("i", result); }
[Fact] public void TestPointerExceedsBounds() { var instance = new Method_id_483(); string[,] strMatrix = new string[,] {{"a","b"},{"c","d"}}; string[,] find = new string[,] {{"x"}}; string result = instance.ConstrctionPatterStr(strMatrix, find, 2, 2); Assert.Equal("", result); }
[Fact] public void TestSingleCellPattern() { var instance = new Method_id_483(); string[,] strMatrix = new string[,] {{"a","b"},{"c","d"}}; string[,] find = new string[,] {{"x"}}; string result = instance.ConstrctionPatterStr(strMatrix, find, 0, 0); Assert.Equal("a", result); }
[Fact] public void TestFullMatrixPattern() { var instance = new Method_id_483(); string[,] strMatrix = new string[,] {{"a","b"},{"c","d"}}; string[,] find = new string[,] {{"x","y"},{"z","w"}}; string result = instance.ConstrctionPatterStr(strMatrix, find, 0, 0); Assert.Equal("abcd", result); }
[Fact] public void TestPatternAtMiddlePosition() { var instance = new Method_id_483(); string[,] strMatrix = new string[,] {{"a","b","c","d"},{"e","f","g","h"},{"i","j","k","l"},{"m","n","o","p"}}; string[,] find = new string[,] {{"x","y"},{"z","w"}}; string result = instance.ConstrctionPatterStr(strMatrix, find, 1, 1); Assert.Equal("fgjk", result); }
[Fact] public void TestPatternJustFitsAtBottomRight() { var instance = new Method_id_483(); string[,] strMatrix = new string[,] {{"a","b","c"},{"d","e","f"},{"g","h","i"}}; string[,] find = new string[,] {{"x","y"},{"z","w"}}; string result = instance.ConstrctionPatterStr(strMatrix, find, 1, 1); Assert.Equal("efhi", result); }
[Fact] public void TestPatternOneStepBeyondBounds() { var instance = new Method_id_483(); string[,] strMatrix = new string[,] {{"a","b","c"},{"d","e","f"},{"g","h","i"}}; string[,] find = new string[,] {{"x","y"},{"z","w"}}; string result = instance.ConstrctionPatterStr(strMatrix, find, 2, 1); Assert.Equal("", result); }
[Fact] public void TestEmptyPatternSize() { var instance = new Method_id_483(); string[,] strMatrix = new string[,] {{"a","b"},{"c","d"}}; string[,] find = new string[0,0]; string result = instance.ConstrctionPatterStr(strMatrix, find, 0, 0); Assert.Equal("", result); }
[Fact] public void TestSingleRowPattern() { var instance = new Method_id_483(); string[,] strMatrix = new string[,] {{"a","b","c"},{"d","e","f"}}; string[,] find = new string[,] {{"x","y","z"}}; string result = instance.ConstrctionPatterStr(strMatrix, find, 0, 0); Assert.Equal("abc", result); }
[Fact] public void TestSingleColumnPattern() { var instance = new Method_id_483(); string[,] strMatrix = new string[,] {{"a","b"},{"c","d"},{"e","f"}}; string[,] find = new string[,] {{"x"},{"y"},{"z"}}; string result = instance.ConstrctionPatterStr(strMatrix, find, 0, 0); Assert.Equal("ace", result); }

    }
}
