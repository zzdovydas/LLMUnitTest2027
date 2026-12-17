using Xunit;

namespace focal.Tests
{
    public class Method_id_410Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringWithEmptySubstringsReturnsEmptyString() { string input = ""; string[] substrings = new string[0]; string result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal("", result); }
[Fact] internal void TestEmptyStringWithSubstringsReturnsEmptyString() { string input = ""; string[] substrings = new string[] { "test", "hello" }; string result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal("", result); }
[Fact] internal void TestNonEmptyStringWithEmptySubstringsReturnsOriginalString() { string input = "hello world"; string[] substrings = new string[0]; string result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal("hello world", result); }
[Fact] internal void TestRemoveSingleSubstring() { string input = "hello world"; string[] substrings = new string[] { "world" }; string result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal("hello ", result); }
[Fact] internal void TestRemoveMultipleSubstrings() { string input = "hello world test"; string[] substrings = new string[] { "hello", "test" }; string result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal(" world ", result); }
[Fact] internal void TestRemoveSubstringNotPresent() { string input = "hello world"; string[] substrings = new string[] { "foo" }; string result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal("hello world", result); }
[Fact] internal void TestRemoveMultipleOccurrencesOfSubstring() { string input = "hello hello world"; string[] substrings = new string[] { "hello" }; string result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal("  world", result); }
[Fact] internal void TestRemoveOverlappingSubstrings() { string input = "abcabc"; string[] substrings = new string[] { "abc", "bc" }; string result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal("", result); }
[Fact] internal void TestRemoveEmptyStringSubstring() { string input = "hello world"; string[] substrings = new string[] { "" }; string result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal("hello world", result); }
[Fact] internal void TestRemoveEntireString() { string input = "test"; string[] substrings = new string[] { "test" }; string result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal("", result); }
[Fact] internal void TestRemoveSubstringsWithSpecialCharacters() { string input = "hello@world#test"; string[] substrings = new string[] { "@", "#" }; string result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal("helloworldtest", result); }
[Fact] internal void TestRemoveSubstringsInOrder() { string input = "abcdef"; string[] substrings = new string[] { "abc", "def" }; string result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal("", result); }

    }
}
