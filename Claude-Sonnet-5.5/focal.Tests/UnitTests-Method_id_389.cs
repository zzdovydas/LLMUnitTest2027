using Xunit;

namespace focal.Tests
{
    public class Method_id_389Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("", result); }
[Fact] public void TestSingleCharacterReturnsSameCharacter() { string input = "a"; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("a", result); }
[Fact] public void TestMultipleCharactersReturnsReversedString() { string input = "hello"; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("olleh", result); }
[Fact] public void TestPalindromeReturnsSameString() { string input = "racecar"; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("racecar", result); }
[Fact] public void TestStringWithSpacesAndSymbolsReturnsReversed() { string input = "a b!c"; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("c!b a", result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_389.reverseStringRecursively(null)); }

    }
}
