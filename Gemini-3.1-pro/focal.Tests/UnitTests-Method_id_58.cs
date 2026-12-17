using Xunit;

namespace focal.Tests
{
    public class Method_id_58Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEvenLengthPalindromeReturnsTrue() { string input = "abba"; bool result = Method_id_58.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestOddLengthPalindromeReturnsTrue() { string input = "racecar"; bool result = Method_id_58.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestInvalidPalindromeFirstCharacterMismatchReturnsFalse() { string input = "hello"; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestInvalidPalindromeMidStringMismatchReturnsFalse() { string input = "radxcar"; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { string input = "a"; bool result = Method_id_58.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestEmptyStringReturnsFalse() { string input = ""; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestNullStringThrowsNullReferenceException() { string input = null; System.Action act = () => Method_id_58.IsPalindrome(input); Assert.Throws<System.NullReferenceException>(act); }

    }
}
