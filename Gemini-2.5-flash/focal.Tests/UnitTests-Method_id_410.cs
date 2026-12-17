using Xunit;

namespace focal.Tests
{
    public class Method_id_410Tests
    {
        // Generated tests will be inserted below.
[Fact] public void TestNullSubstringsArrayThrowsNullReferenceException() { string s = "test"; string[] substrings = null; Assert.Throws<NullReferenceException>(() => Method_id_410.RemoveSubstrings(s, substrings)); }
[Fact] public void TestSubstringsArrayContainingNullElementThrowsArgumentNullException() { string s = "test"; string[] substrings = new string[] { "a", null, "b" }; Assert.Throws<ArgumentNullException>(() => Method_id_410.RemoveSubstrings(s, substrings)); }
[Fact] public void TestEmptyStringInputReturnsEmptyString() { string s = ""; string[] substrings = new string[] { "a", "b" }; string result = Method_id_410.RemoveSubstrings(s, substrings); Assert.Equal("", result); }
[Fact] public void TestEmptySubstringsArrayReturnsOriginalString() { string s = "hello world"; string[] substrings = new string[0]; string result = Method_id_410.RemoveSubstrings(s, substrings); Assert.Equal("hello world", result); }
[Fact] public void TestBothEmptyReturnsEmptyString() { string s = ""; string[] substrings = new string[0]; string result = Method_id_410.RemoveSubstrings(s, substrings); Assert.Equal("", result); }
[Fact] public void TestNoMatchingSubstringsReturnsOriginalString() { string s = "abc"; string[] substrings = new string[] { "x", "y" }; string result = Method_id_410.RemoveSubstrings(s, substrings); Assert.Equal("abc", result); }
[Fact] public void TestSingleSubstringRemoval() { string s = "hello world"; string[] substrings = new string[] { "world" }; string result = Method_id_410.RemoveSubstrings(s, substrings); Assert.Equal("hello ", result); }
[Fact] public void TestMultipleOccurrencesOfSameSubstring() { string s = "ababab"; string[] substrings = new string[] { "ab" }; string result = Method_id_410.RemoveSubstrings(s, substrings); Assert.Equal("", result); }
[Fact] public void TestSubstringAtStartMiddleEnd() { string s = "prefix_middle_suffix"; string[] substrings = new string[] { "prefix", "_middle_", "suffix" }; string result = Method_id_410.RemoveSubstrings(s, substrings); Assert.Equal("", result); }
[Fact] public void TestCaseSensitivityNoMatch() { string s = "Hello World"; string[] substrings = new string[] { "hello" }; string result = Method_id_410.RemoveSubstrings(s, substrings); Assert.Equal("Hello World", result); }
[Fact] public void TestSubstringsWithSpecialCharactersAndSpaces() { string s = "this is-a string with!_special_chars"; string[] substrings = new string[] { "-a ", "!_" }; string result = Method_id_410.RemoveSubstrings(s, substrings); Assert.Equal("this isstring withspecial_chars", result); }

    }
}
