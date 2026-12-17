using Xunit;

namespace focal.Tests
{
    public class Method_id_54Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrue() { string input = ""; bool result = Method_id_54.CheckPalindrome(input); Assert.True(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { string input = "a"; bool result = Method_id_54.CheckPalindrome(input); Assert.True(result); }
[Theory] [InlineData("racecar")] [InlineData("abba")] [InlineData("madam")] [InlineData("aa")] public void TestPalindromeStringsReturnTrue(string input) { bool result = Method_id_54.CheckPalindrome(input); Assert.True(result); }
[Theory] [InlineData("hello")] [InlineData("ab")] [InlineData("abca")] [InlineData("abcd")] public void TestNonPalindromeStringsReturnFalse(string input) { bool result = Method_id_54.CheckPalindrome(input); Assert.False(result); }
[Fact] public void TestCaseSensitiveReturnsFalse() { string input = "Aa"; bool result = Method_id_54.CheckPalindrome(input); Assert.False(result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_54.CheckPalindrome(null)); }

    }
}
