using Xunit;

namespace focal.Tests
{
    public class Method_id_456Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsEmptyString() { string input = ""; string reversed = ""; int index = 0; string result = Method_id_456.ReverseStringRecursively(input, reversed, index); Assert.Equal("", result); }
[Fact] internal void TestSingleCharacterReturnsCharacter() { string input = "a"; string reversed = ""; int index = 0; string result = Method_id_456.ReverseStringRecursively(input, reversed, index); Assert.Equal("a", result); }
[Fact] internal void TestTwoCharactersReturnsReversed() { string input = "ab"; string reversed = ""; int index = 0; string result = Method_id_456.ReverseStringRecursively(input, reversed, index); Assert.Equal("ba", result); }
[Fact] internal void TestMultipleCharactersReturnsReversed() { string input = "hello"; string reversed = ""; int index = 0; string result = Method_id_456.ReverseStringRecursively(input, reversed, index); Assert.Equal("olleh", result); }
[Fact] internal void TestStringWithSpacesReturnsReversed() { string input = "hello world"; string reversed = ""; int index = 0; string result = Method_id_456.ReverseStringRecursively(input, reversed, index); Assert.Equal("dlrow olleh", result); }
[Fact] internal void TestStringWithSpecialCharactersReturnsReversed() { string input = "a!b@c#"; string reversed = ""; int index = 0; string result = Method_id_456.ReverseStringRecursively(input, reversed, index); Assert.Equal("#c@b!a", result); }
[Fact] internal void TestStringWithNumbersReturnsReversed() { string input = "12345"; string reversed = ""; int index = 0; string result = Method_id_456.ReverseStringRecursively(input, reversed, index); Assert.Equal("54321", result); }
[Fact] internal void TestIndexGreaterThanLengthReturnsReversed() { string input = "test"; string reversed = "tset"; int index = 4; string result = Method_id_456.ReverseStringRecursively(input, reversed, index); Assert.Equal("tset", result); }
[Fact] internal void TestIndexEqualToLengthReturnsReversed() { string input = "abc"; string reversed = "cba"; int index = 3; string result = Method_id_456.ReverseStringRecursively(input, reversed, index); Assert.Equal("cba", result); }
[Fact] internal void TestPalindromicStringReturnsReversed() { string input = "racecar"; string reversed = ""; int index = 0; string result = Method_id_456.ReverseStringRecursively(input, reversed, index); Assert.Equal("racecar", result); }

    }
}
