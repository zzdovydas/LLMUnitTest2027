using Xunit;

namespace focal.Tests
{
    public class Method_id_56Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPositivePalindromeReturnsTrue() { var instance = new Method_id_56(); int number = 121; bool result = instance.IsPalindrome(number); Assert.True(result); }
[Fact] internal void TestSingleDigitReturnsTrue() { var instance = new Method_id_56(); int number = 5; bool result = instance.IsPalindrome(number); Assert.True(result); }
[Fact] internal void TestNonPalindromeReturnsFalse() { var instance = new Method_id_56(); int number = 123; bool result = instance.IsPalindrome(number); Assert.False(result); }
[Fact] internal void TestZeroReturnsTrue() { var instance = new Method_id_56(); int number = 0; bool result = instance.IsPalindrome(number); Assert.True(result); }
[Fact] internal void TestNegativeNumberReturnsFalse() { var instance = new Method_id_56(); int number = -121; bool result = instance.IsPalindrome(number); Assert.False(result); }
[Fact] internal void TestLargePalindromeReturnsTrue() { var instance = new Method_id_56(); int number = 12321; bool result = instance.IsPalindrome(number); Assert.True(result); }
[Fact] internal void TestLargeNonPalindromeReturnsFalse() { var instance = new Method_id_56(); int number = 12345; bool result = instance.IsPalindrome(number); Assert.False(result); }
[Fact] internal void TestTwoDigitPalindromeReturnsTrue() { var instance = new Method_id_56(); int number = 11; bool result = instance.IsPalindrome(number); Assert.True(result); }
[Fact] internal void TestTwoDigitNonPalindromeReturnsFalse() { var instance = new Method_id_56(); int number = 10; bool result = instance.IsPalindrome(number); Assert.False(result); }

    }
}
