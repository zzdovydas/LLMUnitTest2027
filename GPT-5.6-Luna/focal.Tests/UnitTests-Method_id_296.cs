using Xunit;

namespace focal.Tests
{
    public class Method_id_296Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullInputReturnsZero() { string input = null; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("0", result); }
[Fact] void TestEmptyInputReturnsZero() { string input = string.Empty; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("0", result); }
[Fact] void TestSingleWordReturnsOne() { string input = "hello"; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("1", result); }
[Fact] void TestMultipleWordsSeparatedBySingleSpacesReturnsWordCount() { string input = "one two three"; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("3", result); }
[Fact] void TestLeadingAndTrailingWhitespaceIsTrimmed() { string input = "  one two  "; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("2", result); }
[Fact] void TestConsecutiveSpacesCountAsAdditionalSplitEntries() { string input = "one  two"; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("3", result); }
[Fact] void TestWhitespaceOnlyInputReturnsOne() { string input = " \t "; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("1", result); }
[Fact] void TestTabsBetweenWordsAreNotSeparators() { string input = "one\ttwo"; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("1", result); }

    }
}
