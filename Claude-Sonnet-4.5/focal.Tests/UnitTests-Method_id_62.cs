using Xunit;

namespace focal.Tests
{
    public class Method_id_62Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsTrueMethodId62() { string input = string.Empty; bool result = Method_id_62.IsSentencePalindrome(input); Assert.True(result); }
[Fact] internal void TestSingleCharacterReturnsTrueMethodId62() { string input = "a"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.True(result); }
[Fact] internal void TestSimplePalindromeReturnsTrueMethodId62() { string input = "aba"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.True(result); }
[Fact] internal void TestPalindromeWithSpacesReturnsTrueMethodId62() { string input = "A man a plan a canal Panama"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.True(result); }
[Fact] internal void TestPalindromeWithPunctuationReturnsTrueMethodId62() { string input = "race a car"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.False(result); }
[Fact] internal void TestNonPalindromeReturnsFalseMethodId62() { string input = "hello"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.False(result); }
[Fact] internal void TestPalindromeWithMixedCaseReturnsTrueMethodId62() { string input = "RaceCar"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.True(result); }
[Fact] internal void TestPalindromeWithNumbersAndSpecialCharsReturnsTrueMethodId62() { string input = "A1b2B1a"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.True(result); }
[Fact] internal void TestOnlySpecialCharactersReturnsTrueMethodId62() { string input = "!@#$%"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.True(result); }
[Fact] internal void TestOnlyNumbersReturnsTrueMethodId62() { string input = "12321"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.True(result); }
[Fact] internal void TestPalindromeWithSpacesAndPunctuationReturnsTrueMethodId62() { string input = "Was it a car or a cat I saw?"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.True(result); }
[Fact] internal void TestTwoCharacterPalindromeReturnsTrueMethodId62() { string input = "aa"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.True(result); }
[Fact] internal void TestTwoCharacterNonPalindromeReturnsFalseMethodId62() { string input = "ab"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.False(result); }
[Fact] internal void TestLongPalindromeReturnsTrueMethodId62() { string input = "abcdefedcba"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.True(result); }
[Fact] internal void TestLongNonPalindromeReturnsFalseMethodId62() { string input = "abcdefghijk"; bool result = Method_id_62.IsSentencePalindrome(input); Assert.False(result); }

    }
}
