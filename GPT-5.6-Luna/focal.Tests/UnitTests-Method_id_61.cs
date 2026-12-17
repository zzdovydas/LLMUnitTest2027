using Xunit;

namespace focal.Tests
{
    public class Method_id_61Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrue() { Assert.True(Method_id_61.IsPalindrome(string.Empty)); }
[Fact] public void TestSingleCharacterReturnsTrue() { Assert.True(Method_id_61.IsPalindrome("A")); }
[Fact] public void TestCaseInsensitiveEvenPalindromeReturnsTrue() { Assert.True(Method_id_61.IsPalindrome("aA")); }
[Fact] public void TestOddLengthPalindromeReturnsTrue() { Assert.True(Method_id_61.IsPalindrome("RaceCar")); }
[Fact] public void TestNonPalindromeReturnsFalse() { Assert.False(Method_id_61.IsPalindrome("ab")); }
[Fact] public void TestMatchingOuterCharactersThenMismatchReturnsFalse() { Assert.False(Method_id_61.IsPalindrome("abca")); }
[Fact] public void TestNullValueThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_61.IsPalindrome(null)); }

    }
}
