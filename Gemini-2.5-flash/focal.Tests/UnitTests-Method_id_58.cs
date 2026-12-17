using Xunit;

namespace focal.Tests
{
    public class Method_id_58Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<System.NullReferenceException>(() => Method_id_58.IsPalindrome(input)); }
[Fact] public void TestEmptyStringReturnsFalse() { string input = ""; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { string input = "a"; bool result = Method_id_58.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestPalindromeOddLengthReturnsTrue() { string input = "madam"; bool result = Method_id_58.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestPalindromeEvenLengthReturnsTrue() { string input = "abba"; bool result = Method_id_58.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestNonPalindromeOddLengthReturnsFalse() { string input = "hello"; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestNonPalindromeEvenLengthReturnsFalse() { string input = "abcd"; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestCaseSensitiveNonPalindromeReturnsFalse() { string input = "Madam"; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestStringWithSpacesNonPalindromeReturnsFalse() { string input = "race car"; bool result = Method_id_58.IsPalindrome(input); Assert.False(result); }

    }
}
