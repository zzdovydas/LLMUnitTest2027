using Xunit;

namespace focal.Tests
{
    public class Method_id_54Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPalindromeStringReturnsTrue() { string input = "racecar"; bool result = Method_id_54.CheckPalindrome(input); Assert.True(result); }
[Fact] public void TestNonPalindromeStringReturnsFalse() { string input = "hello"; bool result = Method_id_54.CheckPalindrome(input); Assert.False(result); }
[Fact] public void TestEmptyStringReturnsTrue() { string input = ""; bool result = Method_id_54.CheckPalindrome(input); Assert.True(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { string input = "a"; bool result = Method_id_54.CheckPalindrome(input); Assert.True(result); }
[Fact] public void TestTwoSameCharactersReturnsTrue() { string input = "aa"; bool result = Method_id_54.CheckPalindrome(input); Assert.True(result); }
[Fact] public void TestTwoDifferentCharactersReturnsFalse() { string input = "ab"; bool result = Method_id_54.CheckPalindrome(input); Assert.False(result); }
[Fact] public void TestEvenLengthPalindromeReturnsTrue() { string input = "abba"; bool result = Method_id_54.CheckPalindrome(input); Assert.True(result); }
[Fact] public void TestOddLengthPalindromeReturnsTrue() { string input = "aba"; bool result = Method_id_54.CheckPalindrome(input); Assert.True(result); }
[Fact] public void TestNumericPalindromeReturnsTrue() { string input = "12321"; bool result = Method_id_54.CheckPalindrome(input); Assert.True(result); }
[Fact] public void TestMixedCasePalindromeReturnsFalse() { string input = "Aa"; bool result = Method_id_54.CheckPalindrome(input); Assert.False(result); }
[Fact] public void TestLongPalindromeReturnsTrue() { string input = "abcdefedcba"; bool result = Method_id_54.CheckPalindrome(input); Assert.True(result); }
[Fact] public void TestLongNonPalindromeReturnsFalse() { string input = "abcdefghijk"; bool result = Method_id_54.CheckPalindrome(input); Assert.False(result); }

    }
}
