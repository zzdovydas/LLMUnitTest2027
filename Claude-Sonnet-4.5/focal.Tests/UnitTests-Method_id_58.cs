using Xunit;

namespace focal.Tests
{
    public class Method_id_58Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsFalse() { string input = ""; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }
[Fact] internal void TestSingleCharacterReturnsTrue() { string input = "a"; bool result = Method_id_58.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestTwoSameCharactersReturnsTrue() { string input = "aa"; bool result = Method_id_58.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestTwoDifferentCharactersReturnsFalse() { string input = "ab"; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }
[Fact] internal void TestOddLengthPalindromeReturnsTrue() { string input = "racecar"; bool result = Method_id_58.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestEvenLengthPalindromeReturnsTrue() { string input = "abba"; bool result = Method_id_58.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestNonPalindromeReturnsFalse() { string input = "hello"; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }
[Fact] internal void TestPalindromeWithNumbersReturnsTrue() { string input = "12321"; bool result = Method_id_58.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestNonPalindromeWithNumbersReturnsFalse() { string input = "12345"; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }
[Fact] internal void TestLongPalindromeReturnsTrue() { string input = "abcdefedcba"; bool result = Method_id_58.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestLongNonPalindromeReturnsFalse() { string input = "abcdefghijk"; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }
[Fact] internal void TestPalindromeWithSpacesReturnsTrue() { string input = "a a"; bool result = Method_id_58.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestNonPalindromeWithSpacesReturnsFalse() { string input = "a b"; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }

    }
}
