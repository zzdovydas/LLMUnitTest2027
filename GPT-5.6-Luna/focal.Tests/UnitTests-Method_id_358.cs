using Xunit;

namespace focal.Tests
{
    public class Method_id_358Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyPatternReturnsEmptyArray() { var sut = new Method_id_358(); var pattern = string.Empty; var result = sut.FindLongestPrefixSuffixValues(pattern); Assert.Empty(result); }
[Fact] public void TestSingleCharacterPatternReturnsZero() { var sut = new Method_id_358(); var pattern = "A"; var result = sut.FindLongestPrefixSuffixValues(pattern); Assert.Equal(new[] { 0 }, result); }
[Fact] public void TestPatternWithoutRepeatedPrefixesReturnsZeros() { var sut = new Method_id_358(); var pattern = "ABCDE"; var result = sut.FindLongestPrefixSuffixValues(pattern); Assert.Equal(new[] { 0, 0, 0, 0, 0 }, result); }
[Fact] public void TestRepeatedCharactersReturnIncreasingPrefixSuffixValues() { var sut = new Method_id_358(); var pattern = "AAAA"; var result = sut.FindLongestPrefixSuffixValues(pattern); Assert.Equal(new[] { 0, 1, 2, 3 }, result); }
[Fact] public void TestFallbackAndSubsequentMatchProduceCorrectValues() { var sut = new Method_id_358(); var pattern = "AABAAAB"; var result = sut.FindLongestPrefixSuffixValues(pattern); Assert.Equal(new[] { 0, 1, 0, 1, 2, 2, 3 }, result); }
[Fact] public void TestNullPatternThrowsNullReferenceException() { var sut = new Method_id_358(); Assert.Throws<NullReferenceException>(() => sut.FindLongestPrefixSuffixValues(null)); }

    }
}
