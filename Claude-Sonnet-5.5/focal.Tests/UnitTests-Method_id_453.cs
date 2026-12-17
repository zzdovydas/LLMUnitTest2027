using Xunit;

namespace focal.Tests
{
    public class Method_id_453Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPalindromeOddLengthReturnsTrue() { string str = "madam"; int len = 5; bool result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] public void TestPalindromeEvenLengthReturnsTrue() { string str = "abba"; int len = 4; bool result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] public void TestNotPalindromeReturnsFalse() { string str = "hello"; int len = 5; bool result = Method_id_453.IsPalindrome(str, len); Assert.False(result); }
[Fact] public void TestPalindromeCaseInsensitiveReturnsTrue() { string str = "RaceCar"; int len = 7; bool result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] public void TestEmptyStringZeroLengthReturnsTrue() { string str = ""; int len = 0; bool result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { string str = "a"; int len = 1; bool result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] public void TestPartialLengthPalindromeReturnsTrue() { string str = "abcxyz"; int len = 3; bool result = Method_id_453.IsPalindrome(str, len); Assert.False(result); }
[Fact] public void TestPartialLengthPrefixPalindromeReturnsTrue() { string str = "abaxyz"; int len = 3; bool result = Method_id_453.IsPalindrome(str, len); Assert.True(result); }
[Fact] public void TestMismatchAtInnerCharactersReturnsFalse() { string str = "abca"; int len = 4; bool result = Method_id_453.IsPalindrome(str, len); Assert.False(result); }

    }
}
