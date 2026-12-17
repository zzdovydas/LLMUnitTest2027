using Xunit;

namespace focal.Tests
{
    public class Method_id_456Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyString() { string s = ""; string expected = ""; string actual = Method_id_456.ReverseStringRecursively(s, "", 0); Assert.Equal(expected, actual); }
[Fact] public void TestSingleCharacterStringReturnsSameCharacter() { string s = "a"; string expected = "a"; string actual = Method_id_456.ReverseStringRecursively(s, "", 0); Assert.Equal(expected, actual); }
[Fact] public void TestNormalStringReturnsReversedString() { string s = "hello"; string expected = "olleh"; string actual = Method_id_456.ReverseStringRecursively(s, "", 0); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithSpacesReturnsReversedStringWithSpaces() { string s = "hello world"; string expected = "dlrow olleh"; string actual = Method_id_456.ReverseStringRecursively(s, "", 0); Assert.Equal(expected, actual); }
[Fact] public void TestNullStringThrowsNullReferenceException() { string s = null; Assert.Throws<NullReferenceException>(() => Method_id_456.ReverseStringRecursively(s, "", 0)); }

    }
}
