using Xunit;

namespace focal.Tests
{
    public class Method_id_358Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyArray() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues(""); Assert.Empty(result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { var instance = new Method_id_358(); Assert.Throws<NullReferenceException>(() => instance.FindLongestPrefixSuffixValues(null)); }
[Fact] public void TestSingleCharacterReturnsZero() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("a"); Assert.Equal(new int[] { 0 }, result); }
[Fact] public void TestAllSameCharactersIncrementsLength() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("aaaa"); Assert.Equal(new int[] { 0, 1, 2, 3 }, result); }
[Fact] public void TestNoRepeatingCharactersReturnsAllZeros() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("abcd"); Assert.Equal(new int[] { 0, 0, 0, 0 }, result); }
[Fact] public void TestPatternWithFallbackReturnsExpectedValues() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("AAACAAAA"); Assert.Equal(new int[] { 0, 1, 2, 0, 1, 2, 3, 3 }, result); }
[Fact] public void TestPatternAbabcababReturnsExpectedValues() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("ababcabab"); Assert.Equal(new int[] { 0, 0, 1, 2, 0, 1, 2, 3, 4 }, result); }
[Fact] public void TestPatternAabaaabReturnsExpectedValues() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("aabaaab"); Assert.Equal(new int[] { 0, 1, 0, 1, 2, 2, 3 }, result); }

    }
}
