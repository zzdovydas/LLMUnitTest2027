using Xunit;

namespace focal.Tests
{
    public class Method_id_462Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPalindromeNumberReturnsTrue() { int number = 121; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] public void TestNonPalindromeNumberReturnsFalse() { int number = 123; bool result = Method_id_462.CheckNumber(number); Assert.False(result); }
[Fact] public void TestSingleDigitNumberReturnsTrue() { int number = 5; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] public void TestNegativePalindromeNumberReturnsFalse() { int number = -121; bool result = Method_id_462.CheckNumber(number); Assert.False(result); }
[Fact] public void TestZeroReturnsTrue() { int number = 0; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] public void TestNumberWithTrailingZeroReturnsFalse() { int number = 10; bool result = Method_id_462.CheckNumber(number); Assert.False(result); }

    }
}
