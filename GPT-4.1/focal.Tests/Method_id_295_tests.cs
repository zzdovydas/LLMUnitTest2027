using Xunit;

namespace focal.Tests
{
    public class Method_id_295Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleWordInput() { string input = "hello"; string expected = "olleh"; string actual = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestMultipleWordsInput() { string input = "hello world"; string expected = "olleh dlrow"; string actual = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestInputWithMultipleSpacesBetweenWords() { string input = "hi   there"; string expected = "ih   ereht"; string actual = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyStringInput() { string input = ""; string expected = ""; string actual = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestInputWithTrailingSpace() { string input = "hello "; string expected = "olleh "; string actual = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestInputWithSingleSpace() { string input = " "; string expected = " "; string actual = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestInputWithPunctuation() { string input = "hi! there."; string expected = "!ih .ereht"; string actual = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(expected, actual); }

    }
}
