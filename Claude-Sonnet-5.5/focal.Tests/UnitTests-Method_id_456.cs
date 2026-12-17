using Xunit;

namespace focal.Tests
{
    public class Method_id_456Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsReversedUnchanged() { string s = ""; string reversed = ""; int index = 0; string result = Method_id_456.ReverseStringRecursively(s, reversed, index); Assert.Equal("", result); }
[Fact] public void TestSingleCharacterStringReturnsSameCharacter() { string s = "a"; string reversed = ""; int index = 0; string result = Method_id_456.ReverseStringRecursively(s, reversed, index); Assert.Equal("a", result); }
[Fact] public void TestMultipleCharactersReturnsReversedString() { string s = "hello"; string reversed = ""; int index = 0; string result = Method_id_456.ReverseStringRecursively(s, reversed, index); Assert.Equal("olleh", result); }
[Fact] public void TestIndexEqualsLengthReturnsInitialReversed() { string s = "abc"; string reversed = "xyz"; int index = 3; string result = Method_id_456.ReverseStringRecursively(s, reversed, index); Assert.Equal("xyz", result); }
[Fact] public void TestPartialIndexAppendsRemainingReversedCharacters() { string s = "abc"; string reversed = "c"; int index = 1; string result = Method_id_456.ReverseStringRecursively(s, reversed, index); Assert.Equal("cba", result); }
[Fact] public void TestPalindromeReturnsSameString() { string s = "racecar"; string reversed = ""; int index = 0; string result = Method_id_456.ReverseStringRecursively(s, reversed, index); Assert.Equal("racecar", result); }
[Fact] public void TestNullStringThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_456.ReverseStringRecursively(null, "", 0)); }

    }
}
