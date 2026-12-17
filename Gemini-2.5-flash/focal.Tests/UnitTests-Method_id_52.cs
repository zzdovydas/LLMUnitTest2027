using Xunit;

namespace focal.Tests
{
    public class Method_id_52Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestIsAPalindromeReturnsTrueForEvenLengthPalindrome() { Method_id_52 instance = new Method_id_52(); string word = "anna"; bool result = instance.IsAPalindrome(word); Assert.True(result); }
[Fact] public void TestIsAPalindromeReturnsTrueForOddLengthPalindrome() { Method_id_52 instance = new Method_id_52(); string word = "madam"; bool result = instance.IsAPalindrome(word); Assert.True(result); }
[Fact] public void TestIsAPalindromeReturnsTrueForSingleCharacter() { Method_id_52 instance = new Method_id_52(); string word = "a"; bool result = instance.IsAPalindrome(word); Assert.True(result); }
[Fact] public void TestIsAPalindromeReturnsTrueForEmptyString() { Method_id_52 instance = new Method_id_52(); string word = ""; bool result = instance.IsAPalindrome(word); Assert.True(result); }
[Fact] public void TestIsAPalindromeReturnsTrueForCaseInsensitivePalindrome() { Method_id_52 instance = new Method_id_52(); string word = "Racecar"; bool result = instance.IsAPalindrome(word); Assert.True(result); }
[Fact] public void TestIsAPalindromeReturnsFalseForNonPalindromeEvenLength() { Method_id_52 instance = new Method_id_52(); string word = "hello"; bool result = instance.IsAPalindrome(word); Assert.False(result); }
[Fact] public void TestIsAPalindromeReturnsFalseForNonPalindromeOddLength() { Method_id_52 instance = new Method_id_52(); string word = "world"; bool result = instance.IsAPalindrome(word); Assert.False(result); }
[Fact] public void TestIsAPalindromeThrowsNullReferenceExceptionForNullInput() { Method_id_52 instance = new Method_id_52(); Assert.Throws<System.NullReferenceException>(() => instance.IsAPalindrome(null)); }

    }
}
