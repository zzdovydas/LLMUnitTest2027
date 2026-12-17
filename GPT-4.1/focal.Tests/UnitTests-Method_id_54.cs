using Xunit;

namespace focal.Tests
{
    public class Method_id_54Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrue() { string input = string.Empty; bool result = Method_id_54.CheckPalindrome(input); Assert.True(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { string input = "a"; bool result = Method_id_54.CheckPalindrome(input); Assert.True(result); }
[Fact] public void TestPalindromeOddLengthReturnsTrue() { string input = "racecar"; bool result = Method_id_54.CheckPalindrome(input); Assert.True(result); }
[Fact] public void TestPalindromeEvenLengthReturnsTrue() { string input = "abba"; bool result = Method_id_54.CheckPalindrome(input); Assert.True(result); }
[Fact] public void TestNonPalindromeReturnsFalse() { string input = "hello"; bool result = Method_id_54.CheckPalindrome(input); Assert.False(result); }
[Fact] public void TestPalindromeWithSpacesReturnsFalse() { string input = "a b a"; bool result = Method_id_54.CheckPalindrome(input); Assert.False(result); }
[Fact] public void TestCaseSensitivePalindromeReturnsFalse() { string input = "Racecar"; bool result = Method_id_54.CheckPalindrome(input); Assert.False(result); }

    }
}
