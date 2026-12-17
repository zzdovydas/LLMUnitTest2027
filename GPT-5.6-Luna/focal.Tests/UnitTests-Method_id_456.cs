using Xunit;

namespace focal.Tests
{
    public class Method_id_456Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestReversesNonEmptyString() { string input = "hello"; string reversed = ""; int index = 0; string result = Method_id_456.ReverseStringRecursively(input, reversed, index); Assert.Equal("olleh", result); }
[Fact] void TestReturnsEmptyStringForEmptyInput() { string input = ""; string reversed = ""; int index = 0; string result = Method_id_456.ReverseStringRecursively(input, reversed, index); Assert.Equal("", result); }
[Fact] void TestReturnsExistingValueWhenIndexReachesStringLength() { string input = "abc"; string reversed = "already"; int index = input.Length; string result = Method_id_456.ReverseStringRecursively(input, reversed, index); Assert.Equal("already", result); }
[Fact] void TestContinuesReversalFromNonZeroIndex() { string input = "abcd"; string reversed = "seed"; int index = 2; string result = Method_id_456.ReverseStringRecursively(input, reversed, index); Assert.Equal("seedba", result); }
[Fact] void TestTreatsNullReversedAsEmptyDuringConcatenation() { string input = "abc"; string reversed = null; int index = 0; string result = Method_id_456.ReverseStringRecursively(input, reversed, index); Assert.Equal("cba", result); }
[Fact] void TestReturnsNullReversedForEmptyInput() { string input = ""; string reversed = null; int index = 0; string result = Method_id_456.ReverseStringRecursively(input, reversed, index); Assert.Null(result); }
[Fact] void TestNullInputThrowsNullReferenceException() { string input = null; string reversed = ""; int index = 0; Assert.Throws<System.NullReferenceException>(() => Method_id_456.ReverseStringRecursively(input, reversed, index)); }
[Fact] void TestNegativeIndexThrowsIndexOutOfRangeException() { string input = "abc"; string reversed = ""; int index = -1; Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_456.ReverseStringRecursively(input, reversed, index)); }

    }
}
