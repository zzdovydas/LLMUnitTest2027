using Xunit;

namespace focal.Tests
{
    public class Method_id_294Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<System.NullReferenceException>(() => Method_id_294.ReverseStringOp(input)); }
[Fact] public void TestEmptyInputReturnsEmptyString() { string input = string.Empty; string expected = string.Empty; string actual = Method_id_294.ReverseStringOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestSingleCharacterInputReturnsSameCharacter() { string input = "A"; string expected = "A"; string actual = Method_id_294.ReverseStringOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestMultipleCharacterInputReturnsReversedString() { string input = "Hello"; string expected = "olleH"; string actual = Method_id_294.ReverseStringOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestWhitespaceAndPunctuationAreReversed() { string input = "a, b!"; string expected = "!b ,a"; string actual = Method_id_294.ReverseStringOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestUnicodeCharactersAreReversed() { string input = "Café"; string expected = "éfaC"; string actual = Method_id_294.ReverseStringOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestPalindromeInputRemainsUnchanged() { string input = "level"; string expected = "level"; string actual = Method_id_294.ReverseStringOp(input); Assert.Equal(expected, actual); }

    }
}
