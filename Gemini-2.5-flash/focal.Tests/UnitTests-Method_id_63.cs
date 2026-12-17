using Xunit;

namespace focal.Tests
{
    public class Method_id_63Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputReturnsFalse() { var s = (string)null; var result = Method_id_63.IsPalindrome2(s); Assert.False(result); }
[Fact] public void TestEmptyStringReturnsFalse() { var s = ""; var result = Method_id_63.IsPalindrome2(s); Assert.False(result); }
[Fact] public void TestSingleCharacterStringReturnsFalse() { var s = "a"; var result = Method_id_63.IsPalindrome2(s); Assert.False(result); }
[Fact] public void TestSingleCharacterWithSpacesReturnsFalse() { var s = " a "; var result = Method_id_63.IsPalindrome2(s); Assert.False(result); }
[Fact] public void TestSingleCharacterWithPunctuationReturnsFalse() { var s = ".a."; var result = Method_id_63.IsPalindrome2(s); Assert.False(result); }
[Fact] public void TestStringOnlySpacesReturnsFalse() { var s = "   "; var result = Method_id_63.IsPalindrome2(s); Assert.False(result); }
[Fact] public void TestStringOnlyPunctuationReturnsFalse() { var s = ".,;?!"; var result = Method_id_63.IsPalindrome2(s); Assert.False(result); }
[Fact] public void TestSimplePalindromeReturnsTrue() { var s = "madam"; var result = Method_id_63.IsPalindrome2(s); Assert.True(result); }
[Fact] public void TestSimplePalindromeMixedCaseReturnsTrue() { var s = "Madam"; var result = Method_id_63.IsPalindrome2(s); Assert.True(result); }
[Fact] public void TestPalindromeWithSpacesAndPunctuationReturnsTrue() { var s = "A man, a plan, a canal: Panama"; var result = Method_id_63.IsPalindrome2(s); Assert.True(result); }
[Fact] public void TestNonPalindromeReturnsFalse() { var s = "hello"; var result = Method_id_63.IsPalindrome2(s); Assert.False(result); }
[Fact] public void TestNonPalindromeMixedCaseReturnsFalse() { var s = "World"; var result = Method_id_63.IsPalindrome2(s); Assert.False(result); }
[Fact] public void TestNonPalindromeWithSpacesAndPunctuationReturnsFalse() { var s = "This is not a palindrome!"; var result = Method_id_63.IsPalindrome2(s); Assert.False(result); }
[Fact] public void TestPalindromeWithNumbersReturnsTrue() { var s = "121"; var result = Method_id_63.IsPalindrome2(s); Assert.True(result); }
[Fact] public void TestShortPalindromeReturnsTrue() { var s = "anna"; var result = Method_id_63.IsPalindrome2(s); Assert.True(result); }
[Fact] public void TestShortNonPalindromeReturnsFalse() { var s = "ab"; var result = Method_id_63.IsPalindrome2(s); Assert.False(result); }

    }
}
