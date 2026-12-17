using Xunit;

namespace focal.Tests
{
    public class Method_id_52Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullWordThrowsNullReferenceException() { Method_id_52 instance = new Method_id_52(); Assert.Throws<NullReferenceException>(() => instance.IsAPalindrome(null)); }
[Fact] public void TestEmptyStringReturnsTrue() { Method_id_52 instance = new Method_id_52(); string word = ""; bool result = instance.IsAPalindrome(word); Assert.True(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { Method_id_52 instance = new Method_id_52(); string word = "a"; bool result = instance.IsAPalindrome(word); Assert.True(result); }
[Fact] public void TestEvenLengthPalindromeReturnsTrue() { Method_id_52 instance = new Method_id_52(); string word = "abba"; bool result = instance.IsAPalindrome(word); Assert.True(result); }
[Fact] public void TestOddLengthPalindromeReturnsTrue() { Method_id_52 instance = new Method_id_52(); string word = "madam"; bool result = instance.IsAPalindrome(word); Assert.True(result); }
[Fact] public void TestNotAPalindromeReturnsFalse() { Method_id_52 instance = new Method_id_52(); string word = "hello"; bool result = instance.IsAPalindrome(word); Assert.False(result); }
[Fact] public void TestCaseInsensitivePalindromeReturnsTrue() { Method_id_52 instance = new Method_id_52(); string word = "RaceCar"; bool result = instance.IsAPalindrome(word); Assert.True(result); }

    }
}
