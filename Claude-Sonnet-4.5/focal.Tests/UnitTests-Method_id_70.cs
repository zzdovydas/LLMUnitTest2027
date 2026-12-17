using Xunit;

namespace focal.Tests
{
    public class Method_id_70Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPalindromeWithOddLengthReturnsTrue() { string input = "racecar"; bool result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] internal void TestPalindromeWithEvenLengthReturnsTrue() { string input = "abba"; bool result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] internal void TestNonPalindromeReturnsFalse() { string input = "hello"; bool result = Method_id_70.PalindromeChecker(input); Assert.False(result); }
[Fact] internal void TestSingleCharacterReturnsTrue() { string input = "a"; bool result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] internal void TestEmptyStringReturnsTrue() { string input = ""; bool result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] internal void TestTwoSameCharactersReturnsTrue() { string input = "aa"; bool result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] internal void TestTwoDifferentCharactersReturnsFalse() { string input = "ab"; bool result = Method_id_70.PalindromeChecker(input); Assert.False(result); }
[Fact] internal void TestPalindromeWithNumbersReturnsTrue() { string input = "12321"; bool result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] internal void TestPalindromeWithSpecialCharactersReturnsTrue() { string input = "!@#@!"; bool result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] internal void TestMixedCaseNonPalindromeReturnsFalse() { string input = "Racecar"; bool result = Method_id_70.PalindromeChecker(input); Assert.False(result); }
[Fact] internal void TestLongPalindromeReturnsTrue() { string input = "abcdefedcba"; bool result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] internal void TestLongNonPalindromeReturnsFalse() { string input = "abcdefghijk"; bool result = Method_id_70.PalindromeChecker(input); Assert.False(result); }

    }
}
