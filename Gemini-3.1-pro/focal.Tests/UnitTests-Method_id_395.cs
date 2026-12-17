using Xunit;

namespace focal.Tests
{
    public class Method_id_395Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestOddLengthPalindromeReturnsCorrectLength() { string s = "racecar"; int left = 3; int right = 3; int result = Method_id_395.LongestPalindrom_CheckLength(s, left, right); Assert.Equal(7, result); }
[Fact] public void TestEvenLengthPalindromeReturnsCorrectLength() { string s = "abba"; int left = 1; int right = 2; int result = Method_id_395.LongestPalindrom_CheckLength(s, left, right); Assert.Equal(4, result); }
[Fact] public void TestNoMatchReturnsZero() { string s = "abc"; int left = 0; int right = 1; int result = Method_id_395.LongestPalindrom_CheckLength(s, left, right); Assert.Equal(0, result); }
[Fact] public void TestLeftOutOfBoundsReturnsCorrectCalculation() { string s = "a"; int left = -1; int right = 0; int result = Method_id_395.LongestPalindrom_CheckLength(s, left, right); Assert.Equal(0, result); }
[Fact] public void TestRightOutOfBoundsReturnsCorrectCalculation() { string s = "a"; int left = 0; int right = 1; int result = Method_id_395.LongestPalindrom_CheckLength(s, left, right); Assert.Equal(0, result); }
[Fact] public void TestEmptyStringReturnsMinusOne() { string s = ""; int left = 0; int right = 0; int result = Method_id_395.LongestPalindrom_CheckLength(s, left, right); Assert.Equal(-1, result); }
[Fact] public void TestNullStringThrowsNullReferenceException() { Assert.Throws<System.NullReferenceException>(() => Method_id_395.LongestPalindrom_CheckLength(null, 0, 0)); }
[Fact] public void TestIndexOutOfRangeThrowsArgumentOutOfRangeException() { string s = "a"; int left = 5; int right = 0; Assert.Throws<System.ArgumentOutOfRangeException>(() => Method_id_395.LongestPalindrom_CheckLength(s, left, right)); }

    }
}
