using Xunit;

namespace focal.Tests
{
    public class Method_id_296Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputReturnsZero() { string input = null; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("0", result); }
[Fact] public void TestEmptyInputReturnsZero() { string input = ""; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("0", result); }
[Fact] public void TestSingleWordReturnsOne() { string input = "Hello"; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("1", result); }
[Fact] public void TestMultipleWordsReturnCorrectCount() { string input = "Hello World"; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("2", result); }
[Fact] public void TestWhitespaceInputReturnsOne() { string input = "   "; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("1", result); }
[Fact] public void TestWordsWithLeadingAndTrailingSpacesReturnsCorrectCount() { string input = "  Hello World  "; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("2", result); }

    }
}
