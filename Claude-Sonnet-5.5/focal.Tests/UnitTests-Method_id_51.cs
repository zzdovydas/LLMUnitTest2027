using Xunit;

namespace focal.Tests
{
    public class Method_id_51Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSimplePalindromeReturnsTrue() { string input = "madam"; bool result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestNonPalindromeReturnsFalse() { string input = "hello"; bool result = Method_id_51.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestEmptyStringReturnsTrue() { string input = ""; bool result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { string input = "a"; bool result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestOnlySpacesReturnsTrue() { string input = "   "; bool result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestMixedCasePalindromeReturnsTrue() { string input = "RaceCar"; bool result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestPalindromeWithSpacesReturnsTrue() { string input = "A man a plan a canal Panama"; bool result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestEvenLengthPalindromeReturnsTrue() { string input = "abba"; bool result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestMismatchInMiddleReturnsFalse() { string input = "abca"; bool result = Method_id_51.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_51.IsPalindrome(input)); }

    }
}
