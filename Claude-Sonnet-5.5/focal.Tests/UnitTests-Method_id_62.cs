using Xunit;

namespace focal.Tests
{
    public class Method_id_62Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSimplePalindromeReturnsTrue() { string input = "racecar"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.True(result); }
[Fact] public void TestNonPalindromeReturnsFalse() { string input = "hello"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.False(result); }
[Fact] public void TestEmptyStringReturnsTrue() { string input = string.Empty; bool result = Method_id_62.IsSentencePalindrome(input); Assert.True(result); }
[Fact] public void TestSentenceWithSpacesAndPunctuationReturnsTrue() { string input = "A man, a plan, a canal: Panama!"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.True(result); }
[Fact] public void TestMixedCaseReturnsTrue() { string input = "RaceCar"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.True(result); }
[Fact] public void TestOnlyNonLettersReturnsTrue() { string input = "12345 !@#$%"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.True(result); }
[Fact] public void TestDigitsIgnoredNonPalindromeReturnsFalse() { string input = "ab1ba2c"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.False(result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_62.IsSentencePalindrome(null)); }

    }
}
