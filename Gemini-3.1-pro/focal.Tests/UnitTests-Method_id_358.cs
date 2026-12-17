using Xunit;

namespace focal.Tests
{
    public class Method_id_358Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyArray() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues(""); Assert.Empty(result); }
[Fact] public void TestSingleCharacterReturnsArrayWithZero() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("A"); Assert.Equal(new int[] { 0 }, result); }
[Fact] public void TestNoRepeatingPatternsReturnsZeros() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("ABC"); Assert.Equal(new int[] { 0, 0, 0 }, result); }
[Fact] public void TestRepeatingCharactersReturnsIncrementingValues() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("AAAA"); Assert.Equal(new int[] { 0, 1, 2, 3 }, result); }
[Fact] public void TestComplexPatternHitsAllBranches() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("ABAA"); Assert.Equal(new int[] { 0, 0, 1, 1 }, result); }
[Fact] public void TestLongPatternReturnsCorrectLps() { var instance = new Method_id_358(); var result = instance.FindLongestPrefixSuffixValues("AABAACAABAA"); Assert.Equal(new int[] { 0, 1, 0, 1, 2, 0, 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { var instance = new Method_id_358(); Assert.Throws<NullReferenceException>(() => instance.FindLongestPrefixSuffixValues(null)); }

    }
}
