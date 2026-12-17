using Xunit;

namespace focal.Tests
{
    public class Method_id_415Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyArray() { var result = Method_id_415.PrefixFunction(""); Assert.Empty(result); }
[Fact] public void TestSingleCharacterReturnsSingleZero() { var result = Method_id_415.PrefixFunction("a"); Assert.Equal(new int[] { 0 }, result); }
[Fact] public void TestAllSameCharactersReturnsIncreasingValues() { var result = Method_id_415.PrefixFunction("aaa"); Assert.Equal(new int[] { 0, 1, 2 }, result); }
[Fact] public void TestNoMatchingCharactersReturnsAllZeros() { var result = Method_id_415.PrefixFunction("abc"); Assert.Equal(new int[] { 0, 0, 0 }, result); }
[Fact] public void TestRepeatingPatternReturnsExpectedValues() { var result = Method_id_415.PrefixFunction("abab"); Assert.Equal(new int[] { 0, 0, 1, 2 }, result); }
[Fact] public void TestMixedPatternReturnsExpectedValues() { var result = Method_id_415.PrefixFunction("aabaaab"); Assert.Equal(new int[] { 0, 1, 0, 1, 2, 0, 0 }, result); }
[Fact] public void TestNullPatternThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_415.PrefixFunction(null)); }

    }
}
