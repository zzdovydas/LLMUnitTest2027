using Xunit;

namespace focal.Tests
{
    public class Method_id_453Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsPalindromeNullStringThrowsNullReferenceException() { string str = null; int len = 5; Assert.Throws<NullReferenceException>(() => Method_id_453.IsPalindrome(str, len)); }
[Fact] public void IsPalindromeEmptyStringReturnsTrue() { string str = ""; int len = 0; bool result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] public void IsPalindromeSingleCharacterStringReturnsTrue() { string str = "a"; int len = 1; bool result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] public void IsPalindromeEvenLengthPalindromeReturnsTrue() { string str = "level"; int len = 5; bool result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] public void IsPalindromeOddLengthPalindromeReturnsTrue() { string str = "madam"; int len = 5; bool result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] public void IsPalindromeMixedCasePalindromeReturnsTrue() { string str = "Racecar"; int len = 7; bool result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] public void IsPalindromeNonPalindromeReturnsFalse() { string str = "hello"; int len = 5; bool result = Method_id_453.IsPalindrome(str, len); Assert.False(result); }
[Fact] public void IsPalindromeNonPalindromeMixedCaseReturnsFalse() { string str = "World"; int len = 5; bool result = Method_id_453.IsPalindrome(str, len); Assert.False(result); }
[Fact] public void IsPalindromeLengthGreaterThanActualStringLengthThrowsIndexOutOfRangeException() { string str = "abc"; int len = 5; Assert.Throws<IndexOutOfRangeException>(() => Method_id_453.IsPalindrome(str, len)); }
[Fact] public void IsPalindromePartialPalindromeWithinGivenLengthReturnsTrue() { string str = "abacabaXYZ"; int len = 7; bool result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] public void IsPalindromePartialNonPalindromeWithinGivenLengthReturnsFalse() { string str = "abacabXYZ"; int len = 6; bool result = Method_id_453.IsPalindrome(str, len); Assert.False(result); }
[Fact] public void IsPalindromeNegativeLengthReturnsTrue() { string str = "abc"; int len = -1; bool result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }

    }
}
