using Xunit;

namespace focal.Tests
{
    public class Method_id_395Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestOddPalindromeCenterReturnsThree() { string s = "babad"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 1, 1); Assert.Equal(3, result); }
[Fact] public void TestEvenPalindromeCenterReturnsFour() { string s = "abba"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 1, 2); Assert.Equal(4, result); }
[Fact] public void TestNoMatchEvenCenterReturnsZero() { string s = "abc"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 0, 1); Assert.Equal(0, result); }
[Fact] public void TestSingleCharacterReturnsOne() { string s = "a"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 0, 0); Assert.Equal(1, result); }
[Fact] public void TestLeftNegativeStopsLoopReturnsZero() { string s = "abc"; int result = Method_id_395.LongestPalindrom_CheckLength(s, -1, 0); Assert.Equal(0, result); }
[Fact] public void TestRightBeyondLengthStopsLoop() { string s = "abc"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 2, 3); Assert.Equal(0, result); }
[Fact] public void TestEmptyStringReturnsMinusOneForZeroIndices() { string s = ""; int result = Method_id_395.LongestPalindrom_CheckLength(s, 0, 0); Assert.Equal(-1, result); }
[Fact] public void TestExpandsToWholeStringBoundaries() { string s = "racecar"; int result = Method_id_395.LongestPalindrom_CheckLength(s, 3, 3); Assert.Equal(7, result); }
[Fact] public void TestNullStringThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_395.LongestPalindrom_CheckLength(null, 0, 0)); }

    }
}
