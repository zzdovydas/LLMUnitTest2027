using Xunit;

namespace focal.Tests
{
    public class Method_id_462Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestZeroReturnsTrue() { int number = 0; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] void TestPositiveSingleDigitReturnsTrue() { int number = 7; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] void void TestNegativeSingleDigitReturnsTrue() { int number = -7; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] void TestPositiveOddLengthPalindromeReturnsTrue() { int number = 121; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] void TestPositiveEvenLengthPalindromeReturnsTrue() { int number = 1221; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] void TestNegativePalindromeReturnsTrue() { int number = -1221; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] void TestPositiveNonPalindromeReturnsFalse() { int number = 123; bool result = Method_id_462.CheckNumber(number); Assert.False(result); }
[Fact] void TestNegativeNonPalindromeReturnsFalse() { int number = -123; bool result = Method_id_462.CheckNumber(number); Assert.False(result); }
[Fact] void TestTrailingZeroReturnsFalse() { int number = 10; bool result = Method_id_462.CheckNumber(number); Assert.False(result); }
[Fact] void TestLargePalindromeReturnsTrue() { int number = 1000000001; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }

    }
}
