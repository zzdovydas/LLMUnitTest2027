using Xunit;

namespace focal.Tests
{
    public class Method_id_415Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsEmptyArray() { var result = Method_id_415.PrefixFunction(string.Empty); Assert.Empty(result); }
[Fact] internal void TestSingleCharacterReturnsArrayWithZero() { var result = Method_id_415.PrefixFunction("a"); Assert.Single(result); Assert.Equal(0, result[0]); }
[Fact] internal void TestTwoSameCharactersReturnsCorrectPrefix() { var result = Method_id_415.PrefixFunction("aa"); Assert.Equal(2, result.Length); Assert.Equal(0, result[0]); Assert.Equal(1, result[1]); }
[Fact] internal void TestTwoDifferentCharactersReturnsZeros() { var result = Method_id_415.PrefixFunction("ab"); Assert.Equal(2, result.Length); Assert.Equal(0, result[0]); Assert.Equal(0, result[1]); }
[Fact] internal void TestPatternWithNoRepeatingPrefix() { var result = Method_id_415.PrefixFunction("abcd"); Assert.Equal(4, result.Length); Assert.Equal(0, result[0]); Assert.Equal(0, result[1]); Assert.Equal(0, result[2]); Assert.Equal(0, result[3]); }
[Fact] internal void TestPatternWithRepeatingPrefix() { var result = Method_id_415.PrefixFunction("abab"); Assert.Equal(4, result.Length); Assert.Equal(0, result[0]); Assert.Equal(0, result[1]); Assert.Equal(1, result[2]); Assert.Equal(2, result[3]); }
[Fact] internal void TestPatternAllSameCharacters() { var result = Method_id_415.PrefixFunction("aaaa"); Assert.Equal(4, result.Length); Assert.Equal(0, result[0]); Assert.Equal(1, result[1]); Assert.Equal(2, result[2]); Assert.Equal(3, result[3]); }
[Fact] internal void TestPatternWithComplexPrefix() { var result = Method_id_415.PrefixFunction("ababc"); Assert.Equal(5, result.Length); Assert.Equal(0, result[0]); Assert.Equal(0, result[1]); Assert.Equal(1, result[2]); Assert.Equal(2, result[3]); Assert.Equal(0, result[4]); }
[Fact] internal void TestPatternWithLongerRepeatingSequence() { var result = Method_id_415.PrefixFunction("abcabc"); Assert.Equal(6, result.Length); Assert.Equal(0, result[0]); Assert.Equal(0, result[1]); Assert.Equal(0, result[2]); Assert.Equal(1, result[3]); Assert.Equal(2, result[4]); Assert.Equal(3, result[5]); }
[Fact] internal void TestPatternWithPartialMatch() { var result = Method_id_415.PrefixFunction("aabaaab"); Assert.Equal(7, result.Length); Assert.Equal(0, result[0]); Assert.Equal(1, result[1]); Assert.Equal(0, result[2]); Assert.Equal(1, result[3]); Assert.Equal(2, result[4]); Assert.Equal(2, result[5]); Assert.Equal(3, result[6]); }

    }
}
