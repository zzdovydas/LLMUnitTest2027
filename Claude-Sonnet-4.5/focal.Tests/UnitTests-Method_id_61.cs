using Xunit;

namespace focal.Tests
{
    public class Method_id_61Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsTrue() { string input = ""; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestSingleCharacterReturnsTrue() { string input = "a"; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestTwoSameCharactersReturnsTrue() { string input = "aa"; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestTwoDifferentCharactersReturnsFalse() { string input = "ab"; bool result = Method_id_61.IsPalindrome(input); Assert.False(result); }
[Fact] internal void TestOddLengthPalindromeReturnsTrue() { string input = "racecar"; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestEvenLengthPalindromeReturnsTrue() { string input = "noon"; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestNonPalindromeReturnsFalse() { string input = "hello"; bool result = Method_id_61.IsPalindrome(input); Assert.False(result); }
[Fact] internal void TestMixedCasePalindromeReturnsTrue() { string input = "RaceCar"; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestMixedCaseNonPalindromeReturnsFalse() { string input = "RaceBike"; bool result = Method_id_61.IsPalindrome(input); Assert.False(result); }
[Fact] internal void TestUpperCasePalindromeReturnsTrue() { string input = "ABBA"; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestLowerCasePalindromeReturnsTrue() { string input = "abba"; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestLongPalindromeReturnsTrue() { string input = "abcdefedcba"; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestLongNonPalindromeReturnsFalse() { string input = "abcdefghijk"; bool result = Method_id_61.IsPalindrome(input); Assert.False(result); }

    }
}
