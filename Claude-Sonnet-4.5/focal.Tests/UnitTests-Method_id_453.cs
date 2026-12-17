using Xunit;

namespace focal.Tests
{
    public class Method_id_453Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsTrue() { var str = ""; var len = 0; var result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] internal void TestSingleCharacterReturnsTrue() { var str = "a"; var len = 1; var result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] internal void TestTwoSameCharactersReturnsTrue() { var str = "aa"; var len = 2; var result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] internal void TestTwoDifferentCharactersReturnsFalse() { var str = "ab"; var len = 2; var result = Method_id_453.IsPalindrome(str, len); Assert.False(result); }
[Fact] internal void TestOddLengthPalindromeReturnsTrue() { var str = "racecar"; var len = 7; var result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] internal void TestEvenLengthPalindromeReturnsTrue() { var str = "noon"; var len = 4; var result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] internal void TestNonPalindromeReturnsFalse() { var str = "hello"; var len = 5; var result = Method_id_453.IsPalindrome(str, len); Assert.False(result); }
[Fact] internal void TestCaseInsensitivePalindromeReturnsTrue() { var str = "AaBbAa"; var len = 6; var result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] internal void TestCaseInsensitiveNonPalindromeReturnsFalse() { var str = "AaBbCc"; var len = 6; var result = Method_id_453.IsPalindrome(str, len); Assert.False(result); }
[Fact] internal void TestMixedCasePalindromeReturnsTrue() { var str = "AbCbA"; var len = 5; var result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] internal void TestUpperCasePalindromeReturnsTrue() { var str = "ABBA"; var len = 4; var result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] internal void TestLowerCasePalindromeReturnsTrue() { var str = "abba"; var len = 4; var result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] internal void TestFirstCharacterMismatchReturnsFalse() { var str = "abcde"; var len = 5; var result = Method_id_453.IsPalindrome(str, len); Assert.False(result); }
[Fact] internal void TestLastCharacterMismatchReturnsFalse() { var str = "edcba"; var len = 5; var result = Method_id_453.IsPalindrome(str, len); Assert.False(result); }
[Fact] internal void TestMiddleCharactersDifferReturnsFalse() { var str = "abxba"; var len = 5; var result = Method_id_453.IsPalindrome(str, len); Assert.False(result); }

    }
}
