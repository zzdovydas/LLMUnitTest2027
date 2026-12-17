using Xunit;

namespace focal.Tests
{
    public class Method_id_357Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyPatternReturnsAllMinusOne() { var result = Method_id_357.BadCharacterRule("", 0); Assert.Equal(256, result.Length); Assert.All(result, x => Assert.Equal(-1, x)); }
[Fact] public void TestSingleCharacterPattern() { var result = Method_id_357.BadCharacterRule("a", 1); Assert.Equal(0, result['a']); Assert.Equal(-1, result['b']); }
[Fact] public void TestRepeatedCharactersReturnRightmostPosition() { var result = Method_id_357.BadCharacterRule("abcab", 5); Assert.Equal(3, result['a']); Assert.Equal(4, result['b']); Assert.Equal(2, result['c']); Assert.Equal(-1, result['d']); }
[Fact] public void TestLengthSmallerThanPatternIgnoresRemainingCharacters() { var result = Method_id_357.BadCharacterRule("abcdef", 3); Assert.Equal(0, result['a']); Assert.Equal(1, result['b']); Assert.Equal(2, result['c']); Assert.Equal(-1, result['d']); Assert.Equal(-1, result['e']); Assert.Equal(-1, result['f']); }
[Fact] public void TestZeroLengthWithNonEmptyPatternReturnsAllMinusOne() { var result = Method_id_357.BadCharacterRule("abc", 0); Assert.Equal(256, result.Length); Assert.All(result, x => Assert.Equal(-1, x)); }
[Fact] public void TestCharacterOutsideAlphabetThrowsIndexOutOfRangeException() { Assert.Throws<IndexOutOfRangeException>(() => Method_id_357.BadCharacterRule("\u0100", 1)); }
[Fact] public void TestNullPatternWithPositiveLengthThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_357.BadCharacterRule(null, 1)); }
[Fact] public void TestLengthGreaterThanPatternThrowsIndexOutOfRangeException() { Assert.Throws<IndexOutOfRangeException>(() => Method_id_357.BadCharacterRule("ab", 3)); }

    }
}
