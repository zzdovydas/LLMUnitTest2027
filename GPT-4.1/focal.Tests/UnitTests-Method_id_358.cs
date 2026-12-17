using Xunit;

namespace focal.Tests
{
    public class Method_id_358Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyPatternReturnsEmptyArray() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues(""); Assert.Empty(result); }
[Fact] public void TestSingleCharacterPatternReturnsZeroArray() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("a"); Assert.Equal(new int[] { 0 }, result); }
[Fact] public void TestNoRepeatingCharactersReturnsZeroArray() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("abc"); Assert.Equal(new int[] { 0, 0, 0 }, result); }
[Fact] public void TestAllSameCharactersPattern() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("aaaa"); Assert.Equal(new int[] { 0, 1, 2, 3 }, result); }
[Fact] public void TestPartialRepeatPattern() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("aabaacaabaa"); Assert.Equal(new int[] { 0, 1, 0, 1, 2, 0, 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestPatternWithOnePrefixSuffixMatch() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("ababc"); Assert.Equal(new int[] { 0, 0, 1, 2, 0 }, result); }
[Fact] public void TestPatternWithComplexRepeats() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("ababaca"); Assert.Equal(new int[] { 0, 0, 1, 2, 3, 0, 1 }, result); }

    }
}
