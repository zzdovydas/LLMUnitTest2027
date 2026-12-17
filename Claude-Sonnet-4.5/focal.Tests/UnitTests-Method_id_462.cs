using Xunit;

namespace focal.Tests
{
    public class Method_id_462Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPalindromeNumberReturnTrue() { int number = 121; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestSingleDigitNumberReturnTrue() { int number = 7; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestZeroReturnTrue() { int number = 0; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestNonPalindromeNumberReturnFalse() { int number = 123; bool result = Method_id_462.CheckNumber(number); Assert.False(result); }
[Fact] internal void TestNegativeNumberReturnFalse() { int number = -121; bool result = Method_id_462.CheckNumber(number); Assert.False(result); }
[Fact] internal void TestLargePalindromeNumberReturnTrue() { int number = 123454321; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestLargeNonPalindromeNumberReturnFalse() { int number = 123456789; bool result = Method_id_462.CheckNumber(number); Assert.False(result); }
[Fact] internal void TestTwoDigitPalindromeReturnTrue() { int number = 11; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestTwoDigitNonPalindromeReturnFalse() { int number = 10; bool result = Method_id_462.CheckNumber(number); Assert.False(result); }
[Fact] internal void TestEvenLengthPalindromeReturnTrue() { int number = 1221; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestOddLengthPalindromeReturnTrue() { int number = 12321; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }

    }
}
