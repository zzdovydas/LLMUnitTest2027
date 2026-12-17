using Xunit;

namespace focal.Tests
{
    public class Method_id_61Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrue() { string input = ""; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { string input = "a"; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestEvenLengthPalindromeReturnsTrue() { string input = "abba"; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestOddLengthPalindromeReturnsTrue() { string input = "racecar"; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestMixedCasePalindromeReturnsTrue() { string input = "RaceCar"; bool result = Method_id_61.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestNonPalindromeReturnsFalse() { string input = "hello"; bool result = Method_id_61.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestMismatchInMiddleReturnsFalse() { string input = "abca"; bool result = Method_id_61.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_61.IsPalindrome(input)); }

    }
}
