using Xunit;

namespace focal.Tests
{
    public class Method_id_64Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputReturnsFalse() { var result = Method_id_64.IsPalindrome(null); Assert.False(result); }
[Fact] public void TestEmptyStringReturnsFalse() { var result = Method_id_64.IsPalindrome(""); Assert.False(result); }
[Fact] public void TestSingleCharacterReturnsFalse() { var result = Method_id_64.IsPalindrome("a"); Assert.False(result); }
[Fact] public void TestTwoCharactersPalindromeReturnsTrue() { var result = Method_id_64.IsPalindrome("aa"); Assert.True(result); }
[Fact] public void TestTwoCharactersNonPalindromeReturnsFalse() { var result = Method_id_64.IsPalindrome("ab"); Assert.False(result); }
[Fact] public void TestSimplePalindromeReturnsTrue() { var result = Method_id_64.IsPalindrome("racecar"); Assert.True(result); }
[Fact] public void TestSimpleNonPalindromeReturnsFalse() { var result = Method_id_64.IsPalindrome("hello"); Assert.False(result); }
[Fact] public void TestPalindromeWithCapitalLettersReturnsTrue() { var result = Method_id_64.IsPalindrome("RaceCar"); Assert.True(result); }
[Fact] public void TestPalindromeWithSpacesReturnsTrue() { var result = Method_id_64.IsPalindrome("race car"); Assert.True(result); }
[Fact] public void TestPalindromeWithPunctuationReturnsTrue() { var result = Method_id_64.IsPalindrome("A man, a plan, a canal: Panama"); Assert.True(result); }
[Fact] public void TestPalindromeWithAllSeparatorsReturnsTrue() { var result = Method_id_64.IsPalindrome("Was it a car or a cat I saw?"); Assert.True(result); }
[Fact] public void TestOnlySpacesReturnsFalse() { var result = Method_id_64.IsPalindrome("   "); Assert.False(result); }
[Fact] public void TestOnlyPunctuationReturnsFalse() { var result = Method_id_64.IsPalindrome(".,!?"); Assert.False(result); }
[Fact] public void TestSingleCharacterAfterRemovalReturnsFalse() { var result = Method_id_64.IsPalindrome(" a "); Assert.False(result); }
[Fact] public void TestPalindromeWithQuotesReturnsTrue() { var result = Method_id_64.IsPalindrome("'a''a'"); Assert.True(result); }
[Fact] public void TestPalindromeWithCurlyQuotesReturnsTrue() { var result = Method_id_64.IsPalindrome("
[Fact] public void TestPalindromeWithDashesReturnsTrue() { var result = Method_id_64.IsPalindrome("a-b-a"); Assert.True(result); }
[Fact] public void TestPalindromeWithUnderscoresReturnsTrue() { var result = Method_id_64.IsPalindrome("a_b_a"); Assert.True(result); }
[Fact] public void TestPalindromeWithEmDashReturnsTrue() { var result = Method_id_64.IsPalindrome("a—b—a"); Assert.True(result); }
[Fact] public void TestNonPalindromeAfterSeparatorRemovalReturnsFalse() { var result = Method_id_64.IsPalindrome("a, b, c"); Assert.False(result); }
[Fact] public void TestOddLengthPalindromeReturnsTrue() { var result = Method_id_64.IsPalindrome("aba"); Assert.True(result); }
[Fact] public void TestEvenLengthPalindromeReturnsTrue() { var result = Method_id_64.IsPalindrome("abba"); Assert.True(result); }
[Fact] public void TestLongPalindromeReturnsTrue() { var result = Method_id_64.IsPalindrome("abcdcba"); Assert.True(result); }
[Fact] public void TestLongNonPalindromeReturnsFalse() { var result = Method_id_64.IsPalindrome("abcdefg"); Assert.False(result); }

    }
}
