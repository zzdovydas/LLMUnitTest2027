using Xunit;

namespace focal.Tests
{
    public class Method_id_453Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrue() { string input = ""; int len = 0; bool result = Method_id_453.IsPalindrome(input, len); Assert.True(result); }
[Fact] public void TestEvenLengthPalindromeReturnsTrue() { string input = "abba"; int len = 4; bool result = Method_id_453.IsPalindrome(input, len); Assert.True(result); }
[Fact] public void TestMixedCasePalindromeReturnsTrue() { string input = "RaceCar"; int len = 7; bool result = Method_id_453.IsPalindrome(input, len); Assert.True(result); }
[Fact] public void TestNonPalindromeReturnsFalse() { string input = "hello"; int len = 5; bool result = Method_id_453.IsPalindrome(input, len); Assert.False(result); }
[Fact] public void TestSubstringPalindromeReturnsTrue() { string input = "abccbad"; int len = 6; bool result = Method_id_453.IsPalindrome(input, len); Assert.True(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { string input = "a"; int len = 1; bool result = Method_id_453.IsPalindrome(input, len); Assert.True(result); }
[Fact] public void TestLengthExceedsStringThrowsIndexOutOfRangeException() { string input = "a"; int len = 2; Assert.Throws<IndexOutOfRangeException>(() => Method_id_453.IsPalindrome(input, len)); }

    }
}
