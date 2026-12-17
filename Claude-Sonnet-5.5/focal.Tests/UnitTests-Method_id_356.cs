using Xunit;

namespace focal.Tests
{
    public class Method_id_356Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyPatternReturnsZero() { int result = Method_id_356.FindExactPattern("abc", ""); Assert.Equal(0, result); }
[Fact] public void TestPatternLongerThan31ThrowsArgumentException() { string text = new string('a', 40); string pattern = new string('a', 32); Assert.Throws<ArgumentException>(() => Method_id_356.FindExactPattern(text, pattern)); }
[Fact] public void TestPatternOfLength31MatchesAtStart() { string text = new string('a', 31); string pattern = new string('a', 31); int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(0, result); }
[Fact] public void TestPatternFoundInMiddleReturnsIndex() { int result = Method_id_356.FindExactPattern("abcde", "cd"); Assert.Equal(2, result); }
[Fact] public void TestPatternFoundAtStartReturnsZero() { int result = Method_id_356.FindExactPattern("abc", "a"); Assert.Equal(0, result); }
[Fact] public void TestPatternFoundAtEndReturnsLastIndex() { int result = Method_id_356.FindExactPattern("hello world", "world"); Assert.Equal(6, result); }
[Fact] public void TestPatternNotFoundReturnsMinusOne() { int result = Method_id_356.FindExactPattern("abcdef", "xyz"); Assert.Equal(-1, result); }
[Fact] public void TestEmptyTextWithNonEmptyPatternReturnsMinusOne() { int result = Method_id_356.FindExactPattern("", "a"); Assert.Equal(-1, result); }
[Fact] public void TestTextShorterThanPatternReturnsMinusOne() { int result = Method_id_356.FindExactPattern("ab", "abc"); Assert.Equal(-1, result); }
[Fact] public void TestRepeatedCharactersReturnsFirstOccurrence() { int result = Method_id_356.FindExactPattern("aaab", "aab"); Assert.Equal(1, result); }
[Fact] public void TestMultipleOccurrencesReturnsFirstIndex() { int result = Method_id_356.FindExactPattern("abcabc", "bc"); Assert.Equal(1, result); }
[Fact] public void TestPartialMatchThenNoMatchReturnsMinusOne() { int result = Method_id_356.FindExactPattern("abababab", "abc"); Assert.Equal(-1, result); }
[Fact] public void TestNullPatternThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_356.FindExactPattern("abc", null)); }
[Fact] public void TestNullTextWithNonEmptyPatternThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_356.FindExactPattern(null, "a")); }
[Theory] [InlineData("abc", "abc", 0)] [InlineData("xabc", "abc", 1)] [InlineData("abc", "d", -1)] [InlineData("a", "a", 0)] [InlineData("", "", 0)] public void TestFindExactPatternTheory(string text, string pattern, int expected) { int result = Method_id_356.FindExactPattern(text, pattern); Assert.Equal(expected, result); }

    }
}
