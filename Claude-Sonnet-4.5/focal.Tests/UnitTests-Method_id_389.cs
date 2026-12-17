using Xunit;

namespace focal.Tests
{
    public class Method_id_389Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsEmpty() { string input = ""; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("", result); }
[Fact] internal void TestSingleCharacterReturnsSameCharacter() { string input = "a"; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("a", result); }
[Fact] internal void TestTwoCharactersReturnsReversed() { string input = "ab"; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("ba", result); }
[Fact] internal void TestMultipleCharactersReturnsReversed() { string input = "hello"; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("olleh", result); }
[Fact] internal void TestStringWithSpacesReturnsReversed() { string input = "hello world"; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("dlrow olleh", result); }
[Fact] internal void TestStringWithNumbersReturnsReversed() { string input = "abc123"; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("321cba", result); }
[Fact] internal void TestStringWithSpecialCharactersReturnsReversed() { string input = "a!b@c#"; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("#c@b!a", result); }
[Fact] internal void TestPalindromeReturnsReversed() { string input = "madam"; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("madam", result); }
[Fact] internal void TestLongerStringReturnsReversed() { string input = "abcdefghijklmnopqrstuvwxyz"; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("zyxwvutsrqponmlkjihgfedcba", result); }

    }
}
