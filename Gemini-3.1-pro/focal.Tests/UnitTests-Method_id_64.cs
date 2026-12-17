using Xunit;

namespace focal.Tests
{
    public class Method_id_64Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(null)] [InlineData("")] [InlineData("a")] public void IsPalindromeReturnsFalseForNullOrShortStrings(string input) { bool actual = Method_id_64.IsPalindrome(input); Assert.False(actual); }
[Theory] [InlineData(" , ")] [InlineData("a.")] [InlineData("!_")] public void IsPalindromeReturnsFalseForShortStringsAfterCleanUp(string input) { bool actual = Method_id_64.IsPalindrome(input); Assert.False(actual); }
[Theory] [InlineData("aba")] [InlineData("abba")] [InlineData("A man, a plan, a canal: Panama")] [InlineData("No 'x' in Nixon")] public void IsPalindromeReturnsTrueForValidPalindromes(string input) { bool actual = Method_id_64.IsPalindrome(input); Assert.True(actual); }
[Theory] [InlineData("abc")] [InlineData("palindrome")] public void IsPalindromeReturnsFalseForInvalidPalindromes(string input) { bool actual = Method_id_64.IsPalindrome(input); Assert.False(actual); }

    }
}
