using Xunit;

namespace focal.Tests
{
    public class Method_id_56Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPositivePalindromeReturnsTrue() { Method_id_56 obj = new Method_id_56(); int number = 12321; bool result = obj.IsPalindrome(number); Assert.True(result); }
[Fact] public void TestPositiveNonPalindromeReturnsFalse() { Method_id_56 obj = new Method_id_56(); int number = 12345; bool result = obj.IsPalindrome(number); Assert.False(result); }
[Fact] public void TestSingleDigitReturnsTrue() { Method_id_56 obj = new Method_id_56(); int number = 5; bool result = obj.IsPalindrome(number); Assert.True(result); }
[Fact] public void TestNegativeNumberReturnsFalse() { Method_id_56 obj = new Method_id_56(); int number = -121; bool result = obj.IsPalindrome(number); Assert.False(result); }
[Fact] public void TestZeroReturnsTrue() { Method_id_56 obj = new Method_id_56(); int number = 0; bool result = obj.IsPalindrome(number); Assert.True(result); }

    }
}
