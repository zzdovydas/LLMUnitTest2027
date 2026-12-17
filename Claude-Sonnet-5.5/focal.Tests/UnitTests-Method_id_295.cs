using Xunit;

namespace focal.Tests
{
    public class Method_id_295Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleWordIsReversed() { string input = "hello"; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("olleh", result); }
[Fact] public void TestMultipleWordsAreEachReversed() { string input = "hello world"; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("olleh dlrow", result); }
[Fact] public void TestEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("", result); }
[Fact] public void TestMultipleConsecutiveSpacesArePreserved() { string input = "a  b"; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("a  b", result); }
[Fact] public void TestLeadingSpaceIsPreserved() { string input = " ab"; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(" ba", result); }
[Fact] public void TestTrailingSpaceIsPreserved() { string input = "ab "; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("ba ", result); }
[Fact] public void TestSingleSpaceReturnsSingleSpace() { string input = " "; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal(" ", result); }
[Fact] public void TestSingleCharacterWordsRemainUnchanged() { string input = "a b c"; string result = Method_id_295.ReverseStringInSentenceOp(input); Assert.Equal("a b c", result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_295.ReverseStringInSentenceOp(null)); }

    }
}
