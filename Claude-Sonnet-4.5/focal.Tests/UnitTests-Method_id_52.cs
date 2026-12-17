using Xunit;

namespace focal.Tests
{
    public class Method_id_52Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSingleCharacterPalindromeReturnsTrue() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("a"); Assert.True(result); }
[Fact] internal void TestEvenLengthPalindromeReturnsTrue() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("abba"); Assert.True(result); }
[Fact] internal void TestOddLengthPalindromeReturnsTrue() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("racecar"); Assert.True(result); }
[Fact] internal void TestMixedCasePalindromeReturnsTrue() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("RaceCar"); Assert.True(result); }
[Fact] internal void TestUpperCasePalindromeReturnsTrue() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("ABBA"); Assert.True(result); }
[Fact] internal void TestNonPalindromeReturnsFalse() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("hello"); Assert.False(result); }
[Fact] internal void TestTwoCharacterNonPalindromeReturnsFalse() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("ab"); Assert.False(result); }
[Fact] internal void TestTwoCharacterPalindromeReturnsTrue() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("aa"); Assert.True(result); }
[Fact] internal void TestEmptyStringReturnsTrue() { var instance = new Method_id_52(); var result = instance.IsAPalindrome(""); Assert.True(result); }
[Fact] internal void TestLongPalindromeReturnsTrue() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("abcdefedcba"); Assert.True(result); }
[Fact] internal void TestLongNonPalindromeReturnsFalse() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("abcdefghijk"); Assert.False(result); }
[Fact] internal void TestFirstAndLastCharacterMismatchReturnsFalse() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("abcba1"); Assert.False(result); }
[Fact] internal void TestMiddleCharactersMismatchReturnsFalse() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("abxcba"); Assert.False(result); }

    }
}
