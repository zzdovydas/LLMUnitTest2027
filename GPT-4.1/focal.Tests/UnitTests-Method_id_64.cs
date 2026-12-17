using Xunit;

namespace focal.Tests
{
    public class Method_id_64Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullStringReturnsFalse() { var result = Method_id_64.IsPalindrome(null); Assert.False(result); }
[Fact] public void TestEmptyStringReturnsFalse() { var result = Method_id_64.IsPalindrome(""); Assert.False(result); }
[Fact] public void TestSingleCharacterReturnsFalse() { var result = Method_id_64.IsPalindrome("a"); Assert.False(result); }
[Theory] [InlineData("a a")] [InlineData(" ")] [InlineData(",")] public void TestAllRemovedCharactersResultingInLengthLessThanTwoReturnsFalse(string input) { var result = Method_id_64.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestSimplePalindromeReturnsTrue() { var result = Method_id_64.IsPalindrome("aba"); Assert.True(result); }
[Fact] public void TestSimpleNonPalindromeReturnsFalse() { var result = Method_id_64.IsPalindrome("abc"); Assert.False(result); }
[Theory] [InlineData("A man, a plan, a canal, Panama")] [InlineData("Never odd or even!")] [InlineData("Madam, I'm Adam.")] public void TestPalindromeWithUppercaseAndPunctuationReturnsTrue(string input) { var result = Method_id_64.IsPalindrome(input); Assert.True(result); }
[Theory] [InlineData("hello, world!")] [InlineData("palindrome")] public void TestNonPalindromeWithPunctuationReturnsFalse(string input) { var result = Method_id_64.IsPalindrome(input); Assert.False(result); }
[Theory] [InlineData("racecar")] [InlineData("deified")] public void TestPalindromeLowerCaseReturnsTrue(string input) { var result = Method_id_64.IsPalindrome(input); Assert.True(result); }
[Theory] [InlineData("rAceCaR")] [InlineData("DeiFieD")] public void TestPalindromeMixedCaseReturnsTrue(string input) { var result = Method_id_64.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestPalindromeWithSpecialQuotationMarksReturnsTrue() { var result = Method_id_64.IsPalindrome("‘Racecar’"); Assert.True(result); }

    }
}
