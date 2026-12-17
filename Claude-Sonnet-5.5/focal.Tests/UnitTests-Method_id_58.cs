using Xunit;

namespace focal.Tests
{
    public class Method_id_58Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsFalse() { string input = ""; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { string input = "a"; bool result = Method_id_58.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestOddLengthPalindromeReturnsTrue() { string input = "racecar"; bool result = Method_id_58.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestEvenLengthPalindromeReturnsTrue() { string input = "abba"; bool result = Method_id_58.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestNonPalindromeReturnsFalse() { string input = "hello"; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestMismatchAtFirstCharacterReturnsFalse() { string input = "ab"; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestCaseSensitiveMismatchReturnsFalse() { string input = "Aa"; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_58.IsPalindrome(input)); }

    }
}
