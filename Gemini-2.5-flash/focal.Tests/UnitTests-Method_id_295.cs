using Xunit;

namespace focal.Tests
{
    public class Method_id_295Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_295.ReverseStringInSentenceOp(null)); }
[Fact] public void TestEmptyStringReturnsEmptyString() { string input = ""; string expected = ""; string actual = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestSingleWordReversesCorrectly() { string input = "hello"; string expected = "olleh"; string actual = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestMultipleWordsReversesCorrectly() { string input = "hello world"; string expected = "olleh dlrow"; string actual = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(expected, actual); }
[Theory] [InlineData(" ", " ")] [InlineData("  hello", "  olleh")] [InlineData("hello  ", "olleh  ")] [InlineData("  hello  ", "  olleh  ")] [InlineData("hello   world", "olleh   dlrow")] [InlineData("multiple   spaces   between   words", "elpitlum   secaps   neewteb   sdrow")] [InlineData("   ", "   ")] public void TestStringsWithVariousSpaces(string input, string expected) { string actual = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestSentenceWithNumbersAndSymbols() { string input = "123 test!@#"; string expected = "321 #@!tset"; string actual = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(expected, actual); }

    }
}
