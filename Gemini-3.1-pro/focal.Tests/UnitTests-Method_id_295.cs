using Xunit;

namespace focal.Tests
{
    public class Method_id_295Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNormalSentenceReturnsReversedWords() { string input = "Hello World"; string expected = "olleH dlroW"; string actual = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestSingleWordReturnsReversedWord() { string input = "CSharp"; string expected = "prahSC"; string actual = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyStringReturnsEmptyString() { string input = ""; string expected = ""; string actual = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithOnlySpacesReturnsSameSpaces() { string input = "   "; string expected = "   "; string actual = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_295.ReverseStringInSentenceOp(null)); }

    }
}
