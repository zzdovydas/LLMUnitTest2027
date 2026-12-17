using Xunit;

namespace focal.Tests
{
    public class Method_id_390Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_390.reverseStringIteratively(input); Assert.Equal("", result); }
[Fact] public void TestSingleCharacterReturnsSameCharacter() { string input = "a"; string result = Method_id_390.reverseStringIteratively(input); Assert.Equal("a", result); }
[Fact] public void TestMultipleCharactersReturnsReversedString() { string input = "hello"; string result = Method_id_390.reverseStringIteratively(input); Assert.Equal("olleh", result); }
[Fact] public void TestPalindromeReturnsSameString() { string input = "racecar"; string result = Method_id_390.reverseStringIteratively(input); Assert.Equal("racecar", result); }
[Fact] public void TestStringWithSpacesAndSymbolsReturnsReversed() { string input = "a b!1"; string result = Method_id_390.reverseStringIteratively(input); Assert.Equal("1!b a", result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_390.reverseStringIteratively(input)); }

    }
}
