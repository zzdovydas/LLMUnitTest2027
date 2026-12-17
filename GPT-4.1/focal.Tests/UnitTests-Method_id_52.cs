using Xunit;

namespace focal.Tests
{
    public class Method_id_52Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData("madam")] [InlineData("Racecar")] [InlineData("Aibohphobia")] public void TestPalindromeWordsReturnTrue(string input) { var instance = new Method_id_52(); var result = instance.IsAPalindrome(input); Assert.True(result); }
[Theory] [InlineData("hello")] [InlineData("test")] [InlineData("abc")] public void TestNonPalindromeWordsReturnFalse(string input) { var instance = new Method_id_52(); var result = instance.IsAPalindrome(input); Assert.False(result); }
[Fact] public void TestEmptyStringReturnsTrue() { var instance = new Method_id_52(); var result = instance.IsAPalindrome(""); Assert.True(result); }
[Fact] public void TestSingleCharacterStringReturnsTrue() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("a"); Assert.True(result); }

    }
}
