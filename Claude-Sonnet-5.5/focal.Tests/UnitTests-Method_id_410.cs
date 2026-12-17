using Xunit;

namespace focal.Tests
{
    public class Method_id_410Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRemoveSingleSubstring() { string s = "hello world"; string[] subs = new string[] { "world" }; string result = Method_id_410.RemoveSubstrings(s, subs); Assert.Equal("hello ", result); }
[Fact] public void TestRemoveMultipleSubstrings() { string s = "abcdefabc"; string[] subs = new string[] { "abc", "def" }; string result = Method_id_410.RemoveSubstrings(s, subs); Assert.Equal("", result); }
[Fact] public void TestEmptySubstringsArrayReturnsOriginal() { string s = "unchanged"; string[] subs = new string[0]; string result = Method_id_410.RemoveSubstrings(s, subs); Assert.Equal("unchanged", result); }
[Fact] public void TestSubstringNotFoundReturnsOriginal() { string s = "hello"; string[] subs = new string[] { "xyz" }; string result = Method_id_410.RemoveSubstrings(s, subs); Assert.Equal("hello", result); }
[Fact] public void TestEmptyStringInput() { string s = ""; string[] subs = new string[] { "a", "b" }; string result = Method_id_410.RemoveSubstrings(s, subs); Assert.Equal("", result); }
[Fact] public void TestEmptySubstringElementDoesNotChangeString() { string s = "test"; string[] subs = new string[] { "" }; string result = Method_id_410.RemoveSubstrings(s, subs); Assert.Equal("test", result); }
[Fact] public void TestNullStringThrowsNullReferenceException() { string[] subs = new string[] { "a" }; Assert.Throws<NullReferenceException>(() => Method_id_410.RemoveSubstrings(null, subs)); }
[Fact] public void TestNullSubstringsArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_410.RemoveSubstrings("abc", null)); }
[Fact] public void TestNullSubstringElementThrowsArgumentNullException() { string[] subs = new string[] { null }; Assert.Throws<ArgumentNullException>(() => Method_id_410.RemoveSubstrings("abc", subs)); }
[Fact] public void TestSequentialRemovalCreatesNewMatch() { string s = "aabbcc"; string[] subs = new string[] { "bb", "ac" }; string result = Method_id_410.RemoveSubstrings(s, subs); Assert.Equal("ac", result); }

    }
}
