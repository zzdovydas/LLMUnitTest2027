using Xunit;

namespace focal.Tests
{
    public class Method_id_56Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleDigitReturnsTrue() { var instance = new Method_id_56(); var result = instance.IsPalindrome(7); Assert.True(result); }
[Fact] public void TestZeroReturnsTrue() { var instance = new Method_id_56(); var result = instance.IsPalindrome(0); Assert.True(result); }
[Theory] [InlineData(121)] [InlineData(1221)] [InlineData(12321)] [InlineData(11)] public void TestPalindromeNumbersReturnTrue(int number) { var instance = new Method_id_56(); var result = instance.IsPalindrome(number); Assert.True(result); }
[Theory] [InlineData(123)] [InlineData(10)] [InlineData(1234)] [InlineData(12)] public void TestNonPalindromeNumbersReturnFalse(int number) { var instance = new Method_id_56(); var result = instance.IsPalindrome(number); Assert.False(result); }
[Theory] [InlineData(-121)] [InlineData(-1)] [InlineData(-12321)] public void TestNegativeNumbersReturnFalse(int number) { var instance = new Method_id_56(); var result = instance.IsPalindrome(number); Assert.False(result); }
[Fact] public void TestMaxIntReturnsFalse() { var instance = new Method_id_56(); var result = instance.IsPalindrome(int.MaxValue); Assert.False(result); }
[Fact] public void TestMinIntReturnsFalse() { var instance = new Method_id_56(); var result = instance.IsPalindrome(int.MinValue); Assert.False(result); }

    }
}
