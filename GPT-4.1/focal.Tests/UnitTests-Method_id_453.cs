using Xunit;

namespace focal.Tests
{
    public class Method_id_453Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrue() { var result = Method_id_453.IsPalindrome("", 0); Assert.True(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { var result = Method_id_453.IsPalindrome("a", 1); Assert.True(result); }
[Fact] public void TestPalindromeEvenLengthReturnsTrue() { var result = Method_id_453.IsPalindrome("AbBa", 4); Assert.True(result); }
[Fact] public void TestPalindromeOddLengthReturnsTrue() { var result = Method_id_453.IsPalindrome("MadAm", 5); Assert.True(result); }
[Fact] public void TestNonPalindromeReturnsFalse() { var result = Method_id_453.IsPalindrome("hello", 5); Assert.False(result); }
[Fact] public void TestWithCaseDifferenceIsPalindrome() { var result = Method_id_453.IsPalindrome("DeeD", 4); Assert.True(result); }
[Fact] public void TestWithNonLetterCharactersIsPalindrome() { var result = Method_id_453.IsPalindrome("1Aa1", 4); Assert.True(result); }
[Fact] public void TestWithProvidedLengthSmallerThanStringLengthChecksOnlySubstring() { var result = Method_id_453.IsPalindrome("abcbaX", 5); Assert.True(result); }
[Fact] public void TestWithProvidedLengthNotAPalindrome() { var result = Method_id_453.IsPalindrome("abcde", 5); Assert.False(result); }

    }
}
