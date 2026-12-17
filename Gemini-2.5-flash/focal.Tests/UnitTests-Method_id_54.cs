using Xunit;

namespace focal.Tests
{
    public class Method_id_54Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CheckPalindromeReturnsTrueForEmptyString() { string str = ""; bool result = Method_id_54.CheckPalindrome(str); Assert.True(result); }
[Fact] public void CheckPalindromeReturnsTrueForSingleCharacter() { string str = "a"; bool result = Method_id_54.CheckPalindrome(str); Assert.True(result); }
[Fact] public void CheckPalindromeReturnsTrueForEvenLengthPalindrome() { string str = "madam"; bool result = Method_id_54.CheckPalindrome(str); Assert.True(result); }
[Fact] public void CheckPalindromeReturnsTrueForOddLengthPalindrome() { string str = "racecar"; bool result = Method_id_54.CheckPalindrome(str); Assert.True(result); }
[Fact] public void CheckPalindromeReturnsFalseForNonPalindromeEvenLength() { string str = "hello"; bool result = Method_id_54.CheckPalindrome(str); Assert.False(result); }
[Fact] public void CheckPalindromeReturnsFalseForNonPalindromeOddLength() { string str = "world"; bool result = Method_id_54.CheckPalindrome(str); Assert.False(result); }
[Fact] public void CheckPalindromeReturnsFalseForCaseSensitiveNonPalindrome() { string str = "Madam"; bool result = Method_id_54.CheckPalindrome(str); Assert.False(result); }
[Fact] public void CheckPalindromeReturnsFalseForStringWithSpacesNonPalindrome() { string str = "A man a plan a canal Panama"; bool result = Method_id_54.CheckPalindrome(str); Assert.False(result); }

    }
}
