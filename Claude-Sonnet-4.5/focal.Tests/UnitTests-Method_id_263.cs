using Xunit;

namespace focal.Tests
{
    public class Method_id_263Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestBothStringsEmptyReturnsOneByOneMatrix() { var result = Method_id_263.CreateLevenshteinMatrix(string.Empty, string.Empty); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0, 0]); }
[Fact] internal void TestFirstStringEmptySecondStringNonEmpty() { var result = Method_id_263.CreateLevenshteinMatrix(string.Empty, "abc"); Assert.Equal(1, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[0, 1]); Assert.Equal(2, result[0, 2]); Assert.Equal(3, result[0, 3]); }
[Fact] internal void TestFirstStringNonEmptySecondStringEmpty() { var result = Method_id_263.CreateLevenshteinMatrix("abc", string.Empty); Assert.Equal(4, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[1, 0]); Assert.Equal(2, result[2, 0]); Assert.Equal(3, result[3, 0]); }
[Fact] internal void TestBothStringsNonEmpty() { var result = Method_id_263.CreateLevenshteinMatrix("ab", "cd"); Assert.Equal(3, result.GetLength(0)); Assert.Equal(3, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[0, 1]); Assert.Equal(2, result[0, 2]); Assert.Equal(1, result[1, 0]); Assert.Equal(2, result[2, 0]); }
[Fact] internal void TestSingleCharacterStrings() { var result = Method_id_263.CreateLevenshteinMatrix("a", "b"); Assert.Equal(2, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[0, 1]); Assert.Equal(1, result[1, 0]); }
[Fact] internal void TestLongerStrings() { var result = Method_id_263.CreateLevenshteinMatrix("hello", "world"); Assert.Equal(6, result.GetLength(0)); Assert.Equal(6, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[0, 1]); Assert.Equal(2, result[0, 2]); Assert.Equal(3, result[0, 3]); Assert.Equal(4, result[0, 4]); Assert.Equal(5, result[0, 5]); Assert.Equal(1, result[1, 0]); Assert.Equal(2, result[2, 0]); Assert.Equal(3, result[3, 0]); Assert.Equal(4, result[4, 0]); Assert.Equal(5, result[5, 0]); }

    }
}
