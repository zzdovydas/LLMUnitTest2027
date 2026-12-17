using Xunit;

namespace focal.Tests
{
    public class Method_id_358Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsEmptyArray() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues(""); Assert.Empty(result); }
[Fact] internal void TestSingleCharacterReturnsZero() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("a"); Assert.Equal(new int[] { 0 }, result); }
[Fact] internal void TestNoMatchingPrefixSuffix() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("abcde"); Assert.Equal(new int[] { 0, 0, 0, 0, 0 }, result); }
[Fact] internal void TestAllSameCharacters() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("aaaa"); Assert.Equal(new int[] { 0, 1, 2, 3 }, result); }
[Fact] internal void TestPatternWithPartialMatch() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("ababc"); Assert.Equal(new int[] { 0, 0, 1, 2, 0 }, result); }
[Fact] internal void TestPatternWithRepeatingSubstring() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("abcabc"); Assert.Equal(new int[] { 0, 0, 0, 1, 2, 3 }, result); }
[Fact] internal void TestPatternWithComplexMatching() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("aabaaa"); Assert.Equal(new int[] { 0, 1, 0, 1, 2, 2 }, result); }
[Fact] internal void TestPatternWithBacktracking() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("aabaaab"); Assert.Equal(new int[] { 0, 1, 0, 1, 2, 2, 3 }, result); }
[Fact] internal void TestTwoCharactersSame() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("aa"); Assert.Equal(new int[] { 0, 1 }, result); }
[Fact] internal void TestTwoCharactersDifferent() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("ab"); Assert.Equal(new int[] { 0, 0 }, result); }
[Fact] internal void TestPatternABACABAD() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("ABACABAD"); Assert.Equal(new int[] { 0, 0, 1, 0, 1, 2, 3, 0 }, result); }
[Fact] internal void TestPatternWithLenBacktrackingToZero() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("abcabcd"); Assert.Equal(new int[] { 0, 0, 0, 1, 2, 3, 0 }, result); }

    }
}
