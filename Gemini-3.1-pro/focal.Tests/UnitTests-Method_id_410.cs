using Xunit;

namespace focal.Tests
{
    public class Method_id_410Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRemoveSubstringsRemovesAllProvidedSubstrings() { string s = "hello world"; string[] substrings = new string[] { "l", "o" }; string result = Method_id_410.RemoveSubstrings(s, substrings); Assert.Equal("he wrd", result); }
[Fact] public void TestRemoveSubstringsEmptyStringReturnsEmpty() { string s = ""; string[] substrings = new string[] { "a" }; string result = Method_id_410.RemoveSubstrings(s, substrings); Assert.Equal("", result); }
[Fact] public void TestRemoveSubstringsEmptySubstringsArrayReturnsOriginalString() { string s = "hello"; string[] substrings = new string[0]; string result = Method_id_410.RemoveSubstrings(s, substrings); Assert.Equal("hello", result); }
[Fact] public void TestRemoveSubstringsNullStringThrowsNullReferenceException() { string s = null; string[] substrings = new string[] { "a" }; Assert.Throws<NullReferenceException>(() => Method_id_410.RemoveSubstrings(s, substrings)); }
[Fact] public void TestRemoveSubstringsNullSubstringsThrowsNullReferenceException() { string s = "hello"; string[] substrings = null; Assert.Throws<NullReferenceException>(() => Method_id_410.RemoveSubstrings(s, substrings)); }
[Fact] public void TestRemoveSubstringsSubstringsContainsEmptyStringThrowsArgumentException() { string s = "hello"; string[] substrings = new string[] { "" }; Assert.Throws<ArgumentException>(() => Method_id_410.RemoveSubstrings(s, substrings)); }
[Fact] public void TestRemoveSubstringsSubstringsContainsNullThrowsArgumentNullException() { string s = "hello"; string[] substrings = new string[] { null }; Assert.Throws<ArgumentNullException>(() => Method_id_410.RemoveSubstrings(s, substrings)); }

    }
}
