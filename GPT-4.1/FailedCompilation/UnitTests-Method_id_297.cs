using Xunit;

namespace focal.Tests
{
    public class Method_id_297Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputReturnsNA() { var result = Method_id_297.FindMaxOccurrencesOp(null); Assert.Equal("N/A", result); }
[Fact] public void TestEmptyInputReturnsNA() { var result = Method_id_297.FindMaxOccurrencesOp(""); Assert.Equal("N/A", result); }
[Fact] public void TestSingleCharacterInputReturnsCharWithCountOne() { var result = Method_id_297.FindMaxOccurrencesOp("a"); Assert.Equal("a (1)", result); }
[Fact] public void TestMultipleDifferentCharactersReturnsAllWithSameMaxCount() { var result = Method_id_297.FindMaxOccurrencesOp("abc"); Assert.Contains("a", result); Assert.Contains("b", result); Assert.Contains("c", result); Assert.EndsWith("(1)", result); }
[Fact] public void TestInputWithSpacesIgnoresSpacesAndReturnsMaxChar() { var result = Method_id_297.FindMaxOccurrencesOp("a a b"); Assert.Contains("a (2)", result) || Assert.Contains("b (1)", result); }
[Fact] public void TestInputWithMultipleMaxCharactersReturnsAllMaxChars() { var result = Method_id_297.FindMaxOccurrencesOp("aabbcc"); Assert.Contains("a", result); Assert.Contains("b", result); Assert.Contains("c", result); Assert.EndsWith("(2)", result); }
[Fact] public void TestInputWithClearWinnerReturnsSingleCharWithMaxCount() { var result = Method_id_297.FindMaxOccurrencesOp("banana"); Assert.Contains("a (3)", result); }
[Fact] public void TestInputWithAllSpacesReturnsNAAndDoesNotError() { var result = Method_id_297.FindMaxOccurrencesOp("    "); Assert.Equal("N/A", result); }

    }
}
