using Xunit;

namespace focal.Tests
{
    public class Method_id_56Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestPalindromeNumberReturnsTrue() { var method = new Method_id_56(); int number = 121; bool result = method.IsPalindrome(number); Assert.True(result); }
[Fact] void TestNonPalindromeNumberReturnsFalse() { var method = new Method_id_56(); int number = 123; bool result = method.IsPalindrome(number); Assert.False(result); }
[Fact] void TestZeroReturnsTrue() { var method = new Method_id_56(); int number = 0; bool result = method.IsPalindrome(number); Assert.True(result); }
[Fact] void TestNegativePalindromeDigitsReturnsFalse() { var method = new Method_id_56(); int number = -121; bool result = method.IsPalindrome(number); Assert.False(result); }
[Fact] void TestSingleDigitNumberReturnsTrue() { var method = new Method_id_56(); int number = 7; bool result = method.IsPalindrome(number); Assert.True(result); }
[Fact] void TestMinimumIntegerReturnsFalse() { var method = new Method_id_56(); int number = int.MinValue; bool result = method.IsPalindrome(number); Assert.False(result); }

    }
}
