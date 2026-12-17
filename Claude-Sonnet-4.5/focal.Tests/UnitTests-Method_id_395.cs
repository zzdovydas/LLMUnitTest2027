using Xunit;

namespace focal.Tests
{
    public class Method_id_395Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsZero() { string s = ""; int result = Method_id_395.LongestPalindrom_CheckLength(s, 0, 0); Assert.Equal(0, result); }
[Fact] internal void TestSingleCharacterReturnsOne() { string s = "a"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 0, 0); Assert.Equal(1, result); }
[Fact] internal void TestOddLengthPalindromeCenter() { string s = "racecar"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 3, 3); Assert.Equal(7, result); }
[Fact] internal void TestEvenLengthPalindromeBetweenChars() { string s = "abba"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 1, 2); Assert.Equal(4, result); }
[Fact] internal void TestNonPalindromeStartingPosition() { string s = "abcdef"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 2, 3); Assert.Equal(0, result); }
[Fact] internal void TestPartialPalindromeAtStart() { string s = "aabcd"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 0, 1); Assert.Equal(0, result); }
[Fact] internal void TestPartialPalindromeAtEnd() { string s = "abcdd"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 3, 4); Assert.Equal(2, result); }
[Fact] internal void TestLeftBoundaryReached() { string s = "aaa"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 0, 0); Assert.Equal(1, result); }
[Fact] internal void TestRightBoundaryReached() { string s = "abc"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 2, 2); Assert.Equal(1, result); }
[Fact] internal void TestBothBoundariesReached() { string s = "aba"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 1, 1); Assert.Equal(3, result); }
[Fact] internal void TestAllSameCharacters() { string s = "aaaa"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 1, 2); Assert.Equal(4, result); }
[Fact] internal void TestLeftGreaterThanRight() { string s = "abcba"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 3, 1); Assert.Equal(0, result); }
[Fact] internal void TestLeftEqualsRight() { string s = "abcba"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 2, 2); Assert.Equal(5, result); }
[Fact] internal void TestMismatchAtStartPositions() { string s = "abcd"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 1, 2); Assert.Equal(0, result); }
[Fact] internal void TestLongPalindromeString() { string s = "abcdcba"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 3, 3); Assert.Equal(7, result); }
[Fact] internal void TestTwoCharacterMatch() { string s = "aa"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 0, 1); Assert.Equal(2, result); }
[Fact] internal void TestTwoCharacterNoMatch() { string s = "ab"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 0, 1); Assert.Equal(0, result); }
[Fact] internal void TestNegativeLeftIndex() { string s = "abc"; int result = Method_id_395.LongestPalindrom_CheckLength(s, -1, 0); Assert.Equal(0, result); }
[Fact] internal void TestRightIndexBeyondLength() { string s = "abc"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 2, 3); Assert.Equal(0, result); }

    }
}
