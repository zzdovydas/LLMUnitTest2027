using Xunit;

namespace focal.Tests
{
    public class Method_id_395Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestOddLengthPalindromeSimple() { string s = "aba"; int left = 1; int right = 1; int expected = 3; int actual = Method_id_395.LongestPalindrom_CheckLength(s, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestEvenLengthPalindromeSimple() { string s = "abba"; int left = 1; int right = 2; int expected = 4; int actual = Method_id_395.LongestPalindrom_CheckLength(s, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestSingleCharacterString() { string s = "a"; int left = 0; int right = 0; int expected = 1; int actual = Method_id_395.LongestPalindrom_CheckLength(s, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestNoPalindromeExpansionFromSingleChar() { string s = "abc"; int left = 1; int right = 1; int expected = 1; int actual = Method_id_395.LongestPalindrom_CheckLength(s, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestNoPalindromeExpansionFromTwoChars() { string s = "ab"; int left = 0; int right = 1; int expected = 0; int actual = Method_id_395.LongestPalindrom_CheckLength(s, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestFullStringIsOddPalindrome() { string s = "madam"; int left = 2; int right = 2; int expected = 5; int actual = Method_id_395.LongestPalindrom_CheckLength(s, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestFullStringIsEvenPalindrome() { string s = "noon"; int left = 1; int right = 2; int expected = 4; int actual = Method_id_395.LongestPalindrom_CheckLength(s, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestPalindromeAtStartOfString() { string s = "racecarX"; int left = 3; int right = 3; int expected = 7; int actual = Method_id_395.LongestPalindrom_CheckLength(s, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestPalindromeAtEndOfString() { string s = "Xracecar"; int left = 4; int right = 4; int expected = 7; int actual = Method_id_395.LongestPalindrom_CheckLength(s, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestLongerStringWithNestedPalindrome() { string s = "abacaba"; int left = 3; int right = 3; int expected = 7; int actual = Method_id_395.LongestPalindrom_CheckLength(s, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestNullStringThrowsNullReferenceException() { string s = null; int left = 0; int right = 0; Assert.Throws<System.NullReferenceException>(() => Method_id_395.LongestPalindrom_CheckLength(s, left, right)); }

    }
}
