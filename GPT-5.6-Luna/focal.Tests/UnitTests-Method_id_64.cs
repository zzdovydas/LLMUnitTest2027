using Xunit;

namespace focal.Tests
{
    public class Method_id_64Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullInputReturnsFalse() { string input = null; bool result = Method_id_64.IsPalindrome(input); Assert.False(result); }
[Theory] [InlineData("")] [InlineData("a")] void TestEmptyOrSingleCharacterReturnsFalse(string input) { bool result = Method_id_64.IsPalindrome(input); Assert.False(result); }
[Theory] [InlineData("!!")] [InlineData("a!")] void TestRemovingSeparatorsLeavesFewerThanTwoCharacters(string input) { bool result = Method_id_64.IsPalindrome(input); Assert.False(result); }
[Fact] void TestNormalizedPhrasePalindromeReturnsTrue() { string input = "A man, a plan, a canal: Panama!"; bool result = Method_id_64.IsPalindrome(input); Assert.True(result); }
[Fact] void TestCaseInsensitiveEvenPalindromeReturnsTrue() { string input = "AbBa"; bool result = Method_id_64.IsPalindrome(input); Assert.True(result); }
[Fact] void TestSimpleNonPalindromeReturnsFalse() { string input = "ab"; bool result = Method_id_64.IsPalindrome(input); Assert.False(result); }
[Fact] void TestNonPalindromeAfterMatchingPrefixReturnsFalse() { string input = "abca"; bool result = Method_id_64.IsPalindrome(input); Assert.False(result); }
[Fact] void TestAllSupportedSeparatorsAreIgnored() { string input = "a b,a.b?a!a;a:a(a)'a\"a’a‘a”a“a-a_a—a"; bool result = Method_id_64.IsPalindrome(input); Assert.True(result); }
[Fact] void TestEmDashAndUnderscoreAreIgnored() { string input = "A—b_A"; bool result = Method_id_64.IsPalindrome(input); Assert.True(result); }
[Fact] void TestCurlyQuotesAreIgnored() { string input = "“A”b‘A’"; bool result = Method_id_64.IsPalindrome(input); Assert.True(result); }
[Fact] void TestApostropheAndCommaAreIgnored() { string input = "Madam, I'm Adam"; bool result = Method_id_64.IsPalindrome(input); Assert.True(result); }

    }
}
