using Xunit;

namespace focal.Tests
{
    public class Method_id_62Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrue() { var result = Method_id_62.IsSentencePalindrome(""); Assert.True(result); }
[Fact] public void TestAllNonLettersReturnsTrue() { var result = Method_id_62.IsSentencePalindrome("1234!@#$"); Assert.True(result); }
[Fact] public void TestSingleLetterReturnsTrue() { var result = Method_id_62.IsSentencePalindrome("A"); Assert.True(result); }
[Fact] public void TestSimplePalindromeReturnsTrue() { var result = Method_id_62.IsSentencePalindrome("Madam"); Assert.True(result); }
[Fact] public void TestMixedCasePalindromeReturnsTrue() { var result = Method_id_62.IsSentencePalindrome("MaDaM"); Assert.True(result); }
[Fact] public void TestComplexPalindromeWithSpacesPunctuationReturnsTrue() { var result = Method_id_62.IsSentencePalindrome("A man, a plan, a canal: Panama!"); Assert.True(result); }
[Fact] public void TestNonPalindromeReturnsFalse() { var result = Method_id_62.IsSentencePalindrome("Not a palindrome"); Assert.False(result); }
[Fact] public void TestPalindromeWithNumbersAndSpacesReturnsTrue() { var result = Method_id_62.IsSentencePalindrome("1A 2b 2B a1"); Assert.True(result); }

    }
}
