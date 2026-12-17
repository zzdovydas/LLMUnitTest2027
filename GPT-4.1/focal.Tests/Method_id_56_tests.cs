using Xunit;

namespace focal.Tests
{
    public class Method_id_56Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleDigitPalindromeReturnsTrue() { var instance = new Method_id_56(); int number = 7; bool result = instance.IsPalindrome(number); Assert.True(result); }
[Fact] public void TestNegativeNumberReturnsFalse() { var instance = new Method_id_56(); int number = -121; bool result = instance.IsPalindrome(number); Assert.False(result); }
[Fact] public void TestMultiDigitPalindromeReturnsTrue() { var instance = new Method_id_56(); int number = 1221; bool result = instance.IsPalindrome(number); Assert.True(result); }
[Fact] public void TestNonPalindromeReturnsFalse() { var instance = new Method_id_56(); int number = 123; bool result = instance.IsPalindrome(number); Assert.False(result); }
[Fact] public void TestZeroReturnsTrue() { var instance = new Method_id_56(); int number = 0; bool result = instance.IsPalindrome(number); Assert.True(result); }
[Fact] public void TestLargePalindromeReturnsTrue() { var instance = new Method_id_56(); int number = 123454321; bool result = instance.IsPalindrome(number); Assert.True(result); }
[Fact] public void TestLargeNonPalindromeReturnsFalse() { var instance = new Method_id_56(); int number = 123456789; bool result = instance.IsPalindrome(number); Assert.False(result); }

    }
}
