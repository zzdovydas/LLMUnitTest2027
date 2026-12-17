using Xunit;

namespace focal.Tests
{
    public class Method_id_381Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestExactMatchAtBeginning() { var sut = new Method_id_381(); var result = sut.Search("abcdef", "abc"); Assert.Equal(0, result); }
[Fact] public void TestExactMatchAtEnd() { var sut = new Method_id_381(); var result = sut.Search("abcdef", "def"); Assert.Equal(3, result); }
[Fact] public void TestExactMatchInMiddle() { var sut = new Method_id_381(); var result = sut.Search("abcdef", "cde"); Assert.Equal(2, result); }
[Fact] public void TestNoMatchReturnsMinusOne() { var sut = new Method_id_381(); var result = sut.Search("abcdef", "xyz"); Assert.Equal(-1, result); }
[Fact] public void TestSingleCharacterMatch() { var sut = new Method_id_381(); var result = sut.Search("abcdef", "c"); Assert.Equal(2, result); }
[Fact] public void TestSingleCharacterNoMatch() { var sut = new Method_id_381(); var result = sut.Search("abcdef", "z"); Assert.Equal(-1, result); }
[Fact] public void TestPatternEqualsInput() { var sut = new Method_id_381(); var result = sut.Search("abc", "abc"); Assert.Equal(0, result); }
[Fact] public void TestPatternLongerThanInput() { var sut = new Method_id_381(); var result = sut.Search("ab", "abc"); Assert.Equal(-1, result); }
[Fact] public void TestRepeatingPattern() { var sut = new Method_id_381(); var result = sut.Search("ababcababa", "ababa"); Assert.Equal(5, result); }
[Fact] public void TestPatternWithRepeatingCharacters() { var sut = new Method_id_381(); var result = sut.Search("aaabaaac", "aaac"); Assert.Equal(4, result); }
[Fact] public void TestPartialMatchFollowedByFullMatch() { var sut = new Method_id_381(); var result = sut.Search("ababcabc", "abc"); Assert.Equal(2, result); }
[Fact] public void TestMultiplePartialMatches() { var sut = new Method_id_381(); var result = sut.Search("aaaaab", "aaab"); Assert.Equal(2, result); }
[Fact] public void TestEmptyInput() { var sut = new Method_id_381(); var result = sut.Search("", "abc"); Assert.Equal(-1, result); }
[Fact] public void TestSingleCharacterPattern() { var sut = new Method_id_381(); var result = sut.Search("a", "a"); Assert.Equal(0, result); }
[Fact] public void TestRepeatingPrefixSuffixPattern() { var sut = new Method_id_381(); var result = sut.Search("abababab", "ababab"); Assert.Equal(0, result); }
[Fact] public void TestPatternWithAllSameCharacters() { var sut = new Method_id_381(); var result = sut.Search("aaaaaaa", "aaa"); Assert.Equal(0, result); }
[Fact] public void TestMatchIndexCreationWithRepeatingPrefix() { var sut = new Method_id_381(); var result = sut.Search("abcabcabc", "abcabc"); Assert.Equal(0, result); }
[Fact] public void TestComplexPrefixSuffixPattern() { var sut = new Method_id_381(); var result = sut.Search("abacababc", "ababc"); Assert.Equal(4, result); }
[Fact] public void TestNoMatchWithSimilarCharacters() { var sut = new Method_id_381(); var result = sut.Search("abababac", "ababab"); Assert.Equal(0, result); }
[Fact] public void TestPartialMatchAtEnd() { var sut = new Method_id_381(); var result = sut.Search("abcab", "abcabc"); Assert.Equal(-1, result); }
[Fact] public void TestBacktrackingScenario() { var sut = new Method_id_381(); var result = sut.Search("aabaacaabaa", "aabaa"); Assert.Equal(0, result); }
[Fact] public void TestMismatchAfterPartialMatch() { var sut = new Method_id_381(); var result = sut.Search("abcabx", "abcabc"); Assert.Equal(-1, result); }
[Fact] public void TestPatternAtVeryEnd() { var sut = new Method_id_381(); var result = sut.Search("xyzabc", "abc"); Assert.Equal(3, result); }
[Fact] public void TestLongInputShortPattern() { var sut = new Method_id_381(); var result = sut.Search("abcdefghijklmnopqrstuvwxyz", "xyz"); Assert.Equal(23, result); }
[Fact] public void TestRepeatedMismatchAndBacktrack() { var sut = new Method_id_381(); var result = sut.Search("aaabaaabaaabaaac", "aaabaaac"); Assert.Equal(8, result); }

    }
}
