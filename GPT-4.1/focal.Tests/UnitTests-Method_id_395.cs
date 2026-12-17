using Xunit;

namespace focal.Tests
{
    public class Method_id_395Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleCharacterReturnsOne() { var result = Method_id_395.LongestPalindrom_CheckLength("a", 0, 0); Assert.Equal(1, result); }
[Fact] public void TestDifferentCharactersReturnsZero() { var result = Method_id_395.LongestPalindrom_CheckLength("ab", 0, 1); Assert.Equal(0, result); }
[Fact] public void TestPalindromeOddLength() { var result = Method_id_395.LongestPalindrom_CheckLength("racecar", 3, 3); Assert.Equal(7, result); }
[Fact] public void TestPalindromeEvenLength() { var result = Method_id_395.LongestPalindrom_CheckLength("abba", 1, 2); Assert.Equal(4, result); }
[Fact] public void TestLeftLessThanZeroStopsExpansion() { var result = Method_id_395.LongestPalindrom_CheckLength("abc", 0, 0); Assert.Equal(1, result); }
[Fact] public void TestRightGreaterThanLengthStopsExpansion() { var result = Method_id_395.LongestPalindrom_CheckLength("abc", 2, 2); Assert.Equal(1, result); }
[Fact] public void TestEmptyStringReturnsZero() { var result = Method_id_395.LongestPalindrom_CheckLength("", 0, 0); Assert.Equal(0, result); }
[Fact] public void TestNonPalindromeWithRepeatedChars() { var result = Method_id_395.LongestPalindrom_CheckLength("aabbc", 1, 2); Assert.Equal(2, result); }
[Fact] public void TestWholeStringIsPalindrome() { var result = Method_id_395.LongestPalindrom_CheckLength("madam", 0, 4); Assert.Equal(1, result); }
[Fact] public void TestNegativeLeftIndexDoesNotExpand() { var result = Method_id_395.LongestPalindrom_CheckLength("abc", -1, 0); Assert.Equal(0, result); }
[Fact] public void TestRightIndexAtEndOfStringDoesNotExpand() { var result = Method_id_395.LongestPalindrom_CheckLength("abc", 2, 3); Assert.Equal(0, result); }

    }
}
