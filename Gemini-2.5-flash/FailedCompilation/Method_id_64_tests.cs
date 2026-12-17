using Xunit;

namespace focal.Tests
{
    public class Method_id_64Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputReturnsFalse() { string s = null; bool result = MethodId64.IsPalindrome(s); Assert.False(result); }
[Fact] public void TestEmptyStringReturnsFalse() { string s = ""; bool result = MethodId64.IsPalindrome(s); Assert.False(result); }
[Fact] public void TestSingleCharacterStringReturnsFalse() { string s = "a"; bool result = MethodId64.IsPalindrome(s); Assert.False(result); }
[Fact] public void TestStringWithOnlySpacesReturnsFalse() { string s = "   "; bool result = MethodId64.IsPalindrome(s); Assert.False(result); }
[Fact] public void TestStringWithOnlyPunctuationReturnsFalse() { string s = ",.!?:;()'"; bool result = MethodId64.IsPalindrome(s); Assert.False(result); }
[Fact] public void TestSingleCharacterWithPunctuationReturnsFalse() { string s = "a."; bool result = MethodId64.IsPalindrome(s); Assert.False(result); }
[Fact] public void TestSingleCharacterWithSpacesReturnsFalse() { string s = " a "; bool result = MethodId64.IsPalindrome(s); Assert.False(result); }
[Fact] public void TestShortestEvenLengthPalindromeReturnsTrue() { string s = "aa"; bool result = MethodId64.IsPalindrome(s); Assert.True(result); }
[Fact] public void TestShortestOddLengthPalindromeReturnsTrue() { string s = "aba"; bool result = MethodId64.IsPalindrome(s); Assert.True(result); }
[Fact] public void TestSimplePalindromeEvenLengthReturnsTrue() { string s = "abba"; bool result = MethodId64.IsPalindrome(s); Assert.True(result); }
[Fact] public void TestSimplePalindromeOddLengthReturnsTrue() { string s = "madam"; bool result = MethodId64.IsPalindrome(s); Assert.True(result); }
[Fact] public void TestPalindromeWithMixedCaseReturnsTrue() { string s = "Racecar"; bool result = MethodId64.IsPalindrome(s); Assert.True(result); }
[Fact] public void TestPalindromeWithSpacesAndPunctuationReturnsTrue() { string s = "A man, a plan, a canal: Panama"; bool result = MethodId64.IsPalindrome(s); Assert.True(result); }
[Fact] public void TestPalindromeWithVariousSeparatorsReturnsTrue() { string s = "No-X-P-X-On"; bool result = MethodId64.IsPalindrome(s); Assert.True(result); }
[Fact] public void TestPalindromeWithNumbersReturnsTrue() { string s = "12321"; bool result = MethodId64.IsPalindrome(s); Assert.True(result); }
[Fact] public void TestNonPalindromeSimpleReturnsFalse() { string s = "abc"; bool result = MethodId64.IsPalindrome(s); Assert.False(result); }
[Fact] public void TestNonPalindromeEvenLengthReturnsFalse() { string s = "abcd"; bool result = MethodId64.IsPalindrome(s); Assert.False(result); }
[Fact] public void TestNonPalindromeOddLengthReturnsFalse() { string s = "abcde"; bool result = MethodId64.IsPalindrome(s); Assert.False(result); }
[Fact] public void TestNonPalindromeWithMixedCaseAndPunctuationReturnsFalse() { string s = "Madam, I'm Adamm."; bool result = MethodId64.IsPalindrome(s); Assert.False(result); }
[Fact] public void TestNonPalindromeWithLeadingTrailingPunctuationReturnsFalse() { string s = ".apple!"; bool result = MethodId64.IsPalindrome(s); Assert.False(result); }

    }
}
