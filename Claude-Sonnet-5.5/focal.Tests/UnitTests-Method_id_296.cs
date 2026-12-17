using Xunit;

namespace focal.Tests
{
    public class Method_id_296Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputReturnsZero() { string input = null; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("0", result); }
[Fact] public void TestEmptyStringReturnsZero() { string input = ""; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("0", result); }
[Fact] public void TestSingleWordReturnsOne() { string input = "Hello"; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("1", result); }
[Fact] public void TestMultipleWordsReturnsCount() { string input = "Hello big wide world"; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("4", result); }
[Fact] public void TestLeadingAndTrailingSpacesAreTrimmed() { string input = "   Hello world   "; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("2", result); }
[Fact] public void TestWhitespaceOnlyReturnsOne() { string input = "   "; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("1", result); }
[Fact] public void TestMultipleSpacesBetweenWordsCountsEmptyEntries() { string input = "a  b"; string result = Method_id_296.GetWordCountOp(input); Assert.Equal("3", result); }

    }
}
