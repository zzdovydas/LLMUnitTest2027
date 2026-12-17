using Xunit;

namespace focal.Tests
{
    public class Method_id_453Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyInputReturnsTrue() { string input = string.Empty; int length = 0; bool result = Method_id_453.IsPalindrome(input, length); Assert.True(result); }
[Fact] void TestSingleCharacterReturnsTrue() { string input = "x"; int length = 1; bool result = Method_id_453.IsPalindrome(input, length); Assert.True(result); }
[Fact] void TestEvenLengthPalindromeIgnoresCase() { string input = "aBba"; int length = 4; bool result = Method_id_453.IsPalindrome(input, length); Assert.True(result); }
[Fact] void TestOddLengthPalindromeIgnoresCase() { string input = "RaceCar"; int length = 7; bool result = Method_id_453.IsPalindrome(input, length); Assert.True(result); }
[Fact] void TestFirstPairMismatchReturnsFalse() { string input = "ab"; int length = 2; bool result = Method_id_453.IsPalindrome(input, length); Assert.False(result); }
[Fact] void TestLaterPairMismatchReturnsFalse() { string input = "abca"; int length = 4; bool result = Method_id_453.IsPalindrome(input, length); Assert.False(result); }
[Fact] void TestOnlySpecifiedPrefixIsEvaluated() { string input = "abbaTrailingText"; int length = 4; bool result = Method_id_453.IsPalindrome(input, length); Assert.True(result); }
[Fact] void TestNegativeLengthReturnsTrue() { string input = "notUsed"; int length = -1; bool result = Method_id_453.IsPalindrome(input, length); Assert.True(result); }
[Fact] void TestNullInputWithZeroLengthReturnsTrue() { string input = null; int length = 0; bool result = Method_id_453.IsPalindrome(input, length); Assert.True(result); }
[Fact] void TestNullInputWithPositiveLengthThrowsNullReferenceException() { string input = null; int length = 1; Assert.Throws<System.NullReferenceException>(() => Method_id_453.IsPalindrome(input, length)); }
[Fact] void TestLengthExceedingInputThrowsIndexOutOfRangeException() { string input = "a"; int length = 2; Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_453.IsPalindrome(input, length)); }

    }
}
