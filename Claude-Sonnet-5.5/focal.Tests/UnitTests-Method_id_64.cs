using Xunit;

namespace focal.Tests
{
    public class Method_id_64Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputReturnsFalse() { var result = Method_id_64.IsPalindrome(null); Assert.False(result); }
[Fact] public void TestEmptyStringReturnsFalse() { var result = Method_id_64.IsPalindrome(""); Assert.False(result); }
[Fact] public void TestSingleCharacterReturnsFalse() { var result = Method_id_64.IsPalindrome("a"); Assert.False(result); }
[Theory] [InlineData("a ")] [InlineData(" a")] [InlineData("  ")] [InlineData("...")] [InlineData("!a?")] public void TestStringWithFewerThanTwoCharsAfterCleaningReturnsFalse(string input) { var result = Method_id_64.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestSimpleEvenPalindromeReturnsTrue() { var result = Method_id_64.IsPalindrome("abba"); Assert.True(result); }
[Fact] public void TestSimpleOddPalindromeReturnsTrue() { var result = Method_id_64.IsPalindrome("racecar"); Assert.True(result); }
[Fact] public void TestMixedCasePalindromeReturnsTrue() { var result = Method_id_64.IsPalindrome("RaceCar"); Assert.True(result); }
[Fact] public void TestPalindromeWithPunctuationAndSpacesReturnsTrue() { var result = Method_id_64.IsPalindrome("A man, a plan, a canal: Panama!"); Assert.True(result); }
[Fact] public void TestNonPalindromeReturnsFalse() { var result = Method_id_64.IsPalindrome("hello"); Assert.False(result); }
[Fact] public void TestNonPalindromeMismatchInMiddleReturnsFalse() { var result = Method_id_64.IsPalindrome("abcda"); Assert.False(result); }
[Fact] public void TestTwoCharacterPalindromeReturnsTrue() { var result = Method_id_64.IsPalindrome("aa"); Assert.True(result); }
[Fact] public void TestTwoCharacterNonPalindromeReturnsFalse() { var result = Method_id_64.IsPalindrome("ab"); Assert.False(result); }
[Fact] public void TestPalindromeWithSpecialSeparatorsReturnsTrue() { var result = Method_id_64.IsPalindrome("a-b_c—b\"a"); Assert.False(result); }
[Fact] public void TestPalindromeWithQuotesAndDashesReturnsTrue() { var result = Method_id_64.IsPalindrome("“ab-_—ba”"); Assert.True(result); }

    }
}
