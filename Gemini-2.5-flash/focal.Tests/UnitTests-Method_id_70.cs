using Xunit;

namespace focal.Tests
{
    public class Method_id_70Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void PalindromeCheckerReturnsTrueForPalindromeOddLength() { string input = "racecar"; bool result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] public void PalindromeCheckerReturnsTrueForPalindromeEvenLength() { string input = "madam"; bool result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] public void PalindromeCheckerReturnsTrueForSingleCharacter() { string input = "a"; bool result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] public void PalindromeCheckerReturnsTrueForEmptyString() { string input = ""; bool result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] public void PalindromeCheckerReturnsFalseForNonPalindromeOddLength() { string input = "hello"; bool result = Method_id_70.PalindromeChecker(input); Assert.False(result); }
[Fact] public void PalindromeCheckerReturnsFalseForNonPalindromeEvenLength() { string input = "world"; bool result = Method_id_70.PalindromeChecker(input); Assert.False(result); }
[Fact] public void PalindromeCheckerReturnsFalseForMixedCaseNonPalindrome() { string input = "Racecar"; bool result = Method_id_70.PalindromeChecker(input); Assert.False(result); }

    }
}
