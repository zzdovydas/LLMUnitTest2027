using Xunit;

namespace focal.Tests
{
    public class Method_id_480Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGenerateGridExactSizeReturnsPopulatedGrid() { var instance = new Method_id_480(); var result = instance.GenerateGrid("abcd", 2, 2); Assert.Equal("a", result[0, 0]); Assert.Equal("b", result[0, 1]); Assert.Equal("c", result[1, 0]); Assert.Equal("d", result[1, 1]); }
[Fact] public void TestGenerateGridSmallerStringReturnsPartiallyPopulatedGrid() { var instance = new Method_id_480(); var result = instance.GenerateGrid("a", 2, 2); Assert.Equal("a", result[0, 0]); Assert.Null(result[0, 1]); Assert.Null(result[1, 0]); Assert.Null(result[1, 1]); }
[Fact] public void TestGenerateGridLargerStringReturnsPopulatedGridIgnoringExtraChars() { var instance = new Method_id_480(); var result = instance.GenerateGrid("abcde", 2, 2); Assert.Equal("a", result[0, 0]); Assert.Equal("b", result[0, 1]); Assert.Equal("c", result[1, 0]); Assert.Equal("d", result[1, 1]); }
[Fact] public void TestGenerateGridEmptyStringReturnsEmptyGrid() { var instance = new Method_id_480(); var result = instance.GenerateGrid("", 2, 2); Assert.Null(result[0, 0]); Assert.Null(result[0, 1]); Assert.Null(result[1, 0]); Assert.Null(result[1, 1]); }
[Fact] public void TestGenerateGridNullStringThrowsNullReferenceException() { var instance = new Method_id_480(); Assert.Throws<NullReferenceException>(() => instance.GenerateGrid(null, 2, 2)); }
[Fact] public void TestGenerateGridZeroRowsAndColumnsReturnsEmptyGrid() { var instance = new Method_id_480(); var result = instance.GenerateGrid("abc", 0, 0); Assert.Equal(0, result.Length); }

    }
}
