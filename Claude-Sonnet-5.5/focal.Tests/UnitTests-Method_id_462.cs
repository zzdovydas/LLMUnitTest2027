using Xunit;

namespace focal.Tests
{
    public class Method_id_462Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(121)] [InlineData(12321)] [InlineData(7)] [InlineData(0)] [InlineData(1221)] public void TestPalindromeNumbersReturnTrue(int number) { bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Theory] [InlineData(123)] [InlineData(10)] [InlineData(1234)] [InlineData(100)] public void TestNonPalindromeNumbersReturnFalse(int number) { bool result = Method_id_462.CheckNumber(number); Assert.False(result); }
[Theory] [InlineData(-121)] [InlineData(-1)] [InlineData(-12321)] public void TestNegativeNumbersReturnFalse(int number) { bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] public void TestZeroReturnsTrue() { int number = 0; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] public void TestLargeNonPalindromeOverflowReturnsFalse() { int number = int.MaxValue; bool result = Method_id_462.CheckNumber(number); Assert.False(result); }

    }
}
