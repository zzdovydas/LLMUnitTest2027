using Xunit;

namespace focal.Tests
{
    public class Method_id_51Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsPalindromeEmptyStringReturnsTrue() { var result = Method_id_51.IsPalindrome(""); Assert.True(result); }
[Fact] public void IsPalindromeSingleCharacterReturnsTrue() { var result = Method_id_51.IsPalindrome("a"); Assert.True(result); }
[Fact] public void IsPalindromeWithSpacesReturnsTrue() { var result = Method_id_51.IsPalindrome("nurses run"); Assert.True(result); }
[Fact] public void IsPalindromeCaseInsensitiveReturnsTrue() { var result = Method_id_51.IsPalindrome("RaceCar"); Assert.True(result); }
[Fact] public void IsPalindromeNonPalindromeReturnsFalse() { var result = Method_id_51.IsPalindrome("hello"); Assert.False(result); }
[Fact] public void IsPalindromeSpecialCharactersFalse() { var result = Method_id_51.IsPalindrome("abc, cba"); Assert.False(result); }
[Fact] public void IsPalindromeStringWithOnlySpacesReturnsTrue() { var result = Method_id_51.IsPalindrome("   "); Assert.True(result); }

    }
}
