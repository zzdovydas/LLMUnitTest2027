using Xunit;

namespace focal.Tests
{
    public class Method_id_357Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsArrayWithMinusOnes() { string p = ""; int m = 0; int[] result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(256, result.Length); for(int i = 0; i < 256; i++) { Assert.Equal(-1, result[i]); } }
[Fact] public void TestDistinctCharactersReturnsCorrectIndices() { string p = "abc"; int m = 3; int[] result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(0, result['a']); Assert.Equal(1, result['b']); Assert.Equal(2, result['c']); Assert.Equal(-1, result['d']); }
[Fact] public void TestRepeatingCharactersReturnsRightmostIndices() { string p = "abacaba"; int m = 7; int[] result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(6, result['a']); Assert.Equal(5, result['b']); Assert.Equal(3, result['c']); Assert.Equal(-1, result['d']); }
[Fact] public void TestMLessThanStringLengthOnlyConsidersUpToM() { string p = "abcde"; int m = 3; int[] result = Method_id_357.BadCharacterRule(p, m); Assert.Equal(0, result['a']); Assert.Equal(1, result['b']); Assert.Equal(2, result['c']); Assert.Equal(-1, result['d']); Assert.Equal(-1, result['e']); }
[Fact] public void TestCharacterGreaterThan255ThrowsIndexOutOfRangeException() { string p = ((char)256).ToString(); int m = 1; Assert.Throws<IndexOutOfRangeException>(() => Method_id_357.BadCharacterRule(p, m)); }
[Fact] public void TestMGreaterThanStringLengthThrowsIndexOutOfRangeException() { string p = "a"; int m = 2; Assert.Throws<IndexOutOfRangeException>(() => Method_id_357.BadCharacterRule(p, m)); }

    }
}
