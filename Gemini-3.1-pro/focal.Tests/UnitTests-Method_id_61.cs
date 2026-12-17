using Xunit;

namespace focal.Tests
{
    public class Method_id_61Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrue() { string input = ""; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { string input = "A"; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestEvenLengthPalindromeReturnsTrue() { string input = "Abba"; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestOddLengthPalindromeReturnsTrue() { string input = "Racecar"; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestNonPalindromeReturnsFalse() { string input = "Hello"; bool result = Method_id_61.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_61.IsPalindrome(input)); }

    }
}
