using Xunit;

namespace focal.Tests
{
    public class Method_id_51Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSimplePalindromeReturnsTrue() { var input = "racecar"; var result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestSimpleNonPalindromeReturnsFalse() { var input = "hello"; var result = Method_id_51.IsPalindrome(input); Assert.False(result); }
[Fact] internal void TestPalindromeWithSpacesReturnsTrue() { var input = "race car"; var result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestPalindromeWithMixedCaseReturnsTrue() { var input = "RaceCar"; var result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestPalindromeWithSpacesAndMixedCaseReturnsTrue() { var input = "A man a plan a canal Panama"; var result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestSingleCharacterReturnsTrue() { var input = "a"; var result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestEmptyStringReturnsTrue() { var input = ""; var result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestTwoSameCharactersReturnsTrue() { var input = "aa"; var result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestTwoDifferentCharactersReturnsFalse() { var input = "ab"; var result = Method_id_51.IsPalindrome(input); Assert.False(result); }
[Fact] internal void TestStringWithOnlySpacesReturnsTrue() { var input = "   "; var result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestOddLengthPalindromeReturnsTrue() { var input = "level"; var result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestEvenLengthPalindromeReturnsTrue() { var input = "noon"; var result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] internal void TestNonPalindromeWithSpacesReturnsFalse() { var input = "hello world"; var result = Method_id_51.IsPalindrome(input); Assert.False(result); }
[Fact] internal void TestAlmostPalindromeReturnsFalse() { var input = "raceca"; var result = Method_id_51.IsPalindrome(input); Assert.False(result); }

    }
}
