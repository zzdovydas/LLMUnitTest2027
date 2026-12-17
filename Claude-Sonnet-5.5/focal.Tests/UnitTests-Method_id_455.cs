using Xunit;

namespace focal.Tests
{
    public class Method_id_455Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_455.ReverseTheString(input); Assert.Equal("", result); }
[Fact] public void TestSingleCharacterReturnsSameCharacter() { string input = "a"; string result = Method_id_455.ReverseTheString(input); Assert.Equal("a", result); }
[Theory] [InlineData("hello", "olleh")] [InlineData("abc", "cba")] [InlineData("racecar", "racecar")] [InlineData("12345", "54321")] public void TestReverseStringReturnsReversed(string input, string expected) { string result = Method_id_455.ReverseTheString(input); Assert.Equal(expected, result); }
[Fact] public void TestStringWithSpacesReturnsReversedWithSpaces() { string input = "a b c"; string result = Method_id_455.ReverseTheString(input); Assert.Equal("c b a", result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_455.ReverseTheString(null)); }

    }
}
