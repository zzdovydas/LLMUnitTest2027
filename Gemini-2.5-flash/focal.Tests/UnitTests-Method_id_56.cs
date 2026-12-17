using Xunit;

namespace focal.Tests
{
    public class Method_id_56Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPositivePalindromeReturnsTrue() { Method_id_56 instance = new Method_id_56(); int number = 121; bool result = instance.IsPalindrome(number); Assert.True(result); }
[Fact] public void TestPositiveNonPalindromeReturnsFalse() { Method_id_56 instance = new Method_id_56(); int number = 123; bool result = instance.IsPalindrome(number); Assert.False(result); }
[Fact] public void TestZeroReturnsTrue() { Method_id_56 instance = new Method_id_56(); int number = 0; bool result = instance.IsPalindrome(number); Assert.True(result); }
[Fact] public void TestSingleDigitPositiveReturnsTrue() { Method_id_56 instance = new Method_id_56(); int number = 7; bool result = instance.IsPalindrome(number); Assert.True(result); }
[Fact] public void TestSingleDigitNegativeReturnsFalse() { Method_id_56 instance = new Method_id_56(); int number = -5; bool result = instance.IsPalindrome(number); Assert.False(result); }
[Fact] public void TestNegativeNumberReturnsFalse() { Method_id_56 instance = new Method_id_56(); int number = -121; bool result = instance.IsPalindrome(number); Assert.False(result); }
[Fact] public void TestLargePositivePalindromeReturnsTrue() { Method_id_56 instance = new Method_id_56(); int number = 12321; bool result = instance.IsPalindrome(number); Assert.True(result); }
[Fact] public void TestLargePositiveNonPalindromeReturnsFalse() { Method_id_56 instance = new Method_id_56(); int number = 98765; bool result = instance.IsPalindrome(number); Assert.False(result); }
[Fact] public void TestMaxIntReturnsFalse() { Method_id_56 instance = new Method_id_56(); int number = int.MaxValue; bool result = instance.IsPalindrome(number); Assert.False(result); }
[Fact] public void TestMinIntReturnsFalse() { Method_id_56 instance = new Method_id_56(); int number = int.MinValue; bool result = instance.IsPalindrome(number); Assert.False(result); }

    }
}
