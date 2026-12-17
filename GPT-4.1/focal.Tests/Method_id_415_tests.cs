using Xunit;

namespace focal.Tests
{
    public class Method_id_415Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyArray() { var result = Method_id_415.PrefixFunction(""); Assert.Empty(result); }
[Fact] public void TestSingleCharacterStringReturnsZero() { var result = Method_id_415.PrefixFunction("a"); Assert.Single(result); Assert.Equal(0, result[0]); }
[Fact] public void TestPatternWithNoPrefixMatchesReturnsAllZeros() { var result = Method_id_415.PrefixFunction("abcdef"); Assert.Equal(new int[] { 0, 0, 0, 0, 0, 0 }, result); }
[Fact] public void TestPatternWithSomePrefixMatches() { var result = Method_id_415.PrefixFunction("ababa"); Assert.Equal(new int[] { 0, 0, 1, 2, 3 }, result); }
[Fact] public void TestPatternAllSameCharacters() { var result = Method_id_415.PrefixFunction("aaaaa"); Assert.Equal(new int[] { 0, 1, 2, 3, 4 }, result); }
[Fact] public void TestPatternWithPartialPrefixAtEnd() { var result = Method_id_415.PrefixFunction("abcab"); Assert.Equal(new int[] { 0, 0, 0, 1, 2 }, result); }

    }
}
