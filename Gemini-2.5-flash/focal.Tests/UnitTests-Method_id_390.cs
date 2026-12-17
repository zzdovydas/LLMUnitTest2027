using Xunit;

namespace focal.Tests
{
    public class Method_id_390Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestReverseStringIterativelyNullInputThrowsNullReferenceException() { string str = null; Assert.Throws<NullReferenceException>(() => Method_id_390.reverseStringIteratively(str)); }
[Fact] public void TestReverseStringIterativelyEmptyStringReturnsEmptyString() { string str = string.Empty; string expected = string.Empty; string actual = Method_id_390.reverseStringIteratively(str); Assert.Equal(expected, actual); }
[Fact] public void TestReverseStringIterativelySingleCharacterStringReturnsSameCharacter() { string str = "a"; string expected = "a"; string actual = Method_id_390.reverseStringIteratively(str); Assert.Equal(expected, actual); }
[Fact] public void TestReverseStringIterativelyStandardStringReversesCorrectly() { string str = "abcde"; string expected = "edcba"; string actual = Method_id_390.reverseStringIteratively(str); Assert.Equal(expected, actual); }
[Fact] public void TestReverseStringIterativelyStringWithSpacesReversesCorrectly() { string str = "hello world"; string expected = "dlrow olleh"; string actual = Method_id_390.reverseStringIteratively(str); Assert.Equal(expected, actual); }
[Fact] public void TestReverseStringIterativelyStringWithNumbersAndSymbolsReversesCorrectly() { string str = "123!@#"; string expected = "#@!321"; string actual = Method_id_390.reverseStringIteratively(str); Assert.Equal(expected, actual); }
[Fact] public void TestReverseStringIterativelyPalindromeStringReturnsSameString() { string str = "madam"; string expected = "madam"; string actual = Method_id_390.reverseStringIteratively(str); Assert.Equal(expected, actual); }

    }
}
