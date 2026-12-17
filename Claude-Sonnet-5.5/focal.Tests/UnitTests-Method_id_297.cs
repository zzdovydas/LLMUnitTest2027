using Xunit;

namespace focal.Tests
{
    public class Method_id_297Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputReturnsNA() { string result = Method_id_297.FindMaxOccurrencesOp(null); Assert.Equal("N/A", result); }
[Fact] public void TestEmptyInputReturnsNA() { string result = Method_id_297.FindMaxOccurrencesOp(""); Assert.Equal("N/A", result); }
[Fact] public void TestSingleMaxCharacterReturnsCharAndCount() { string result = Method_id_297.FindMaxOccurrencesOp("aab"); Assert.Equal("a (2)", result); }
[Fact] public void TestMultipleMaxCharactersReturnsAllChars() { string result = Method_id_297.FindMaxOccurrencesOp("abab c"); Assert.Equal("a b (2)", result); }
[Fact] public void TestSpacesAreIgnored() { string result = Method_id_297.FindMaxOccurrencesOp("a a b"); Assert.Equal("a (2)", result); }
[Fact] public void TestSingleCharacterReturnsCharWithCountOne() { string result = Method_id_297.FindMaxOccurrencesOp("x"); Assert.Equal("x (1)", result); }
[Fact] public void TestOnlySpacesThrowsInvalidOperationException() { Assert.Throws<InvalidOperationException>(() => Method_id_297.FindMaxOccurrencesOp("   ")); }
[Fact] public void TestCaseSensitiveCharactersAreDistinct() { string result = Method_id_297.FindMaxOccurrencesOp("aA"); Assert.Equal("a A (1)", result); }

    }
}
