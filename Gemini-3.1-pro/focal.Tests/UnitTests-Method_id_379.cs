using Xunit;

namespace focal.Tests
{
    public class Method_id_379Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(-5)] [InlineData(0)] [InlineData(1)] public void TestIsPrimeReturnsFalseForNumbersLessThanOrEqualToOne(int number) { bool expected = false; bool actual = Method_id_379.IsPrime(number); Assert.Equal(expected, actual); }
[Theory] [InlineData(2)] [InlineData(3)] public void TestIsPrimeReturnsTrueForTwoAndThree(int number) { bool expected = true; bool actual = Method_id_379.IsPrime(number); Assert.Equal(expected, actual); }
[Theory] [InlineData(4)] [InlineData(6)] [InlineData(9)] public void TestIsPrimeReturnsFalseForNumbersDivisibleByTwoOrThree(int number) { bool expected = false; bool actual = Method_id_379.IsPrime(number); Assert.Equal(expected, actual); }
[Theory] [InlineData(25)] [InlineData(35)] public void TestIsPrimeReturnsFalseWhenDivisibleByI(int number) { bool expected = false; bool actual = Method_id_379.IsPrime(number); Assert.Equal(expected, actual); }
[Theory] [InlineData(49)] [InlineData(77)] public void TestIsPrimeReturnsFalseWhenDivisibleByIPlusTwo(int number) { bool expected = false; bool actual = Method_id_379.IsPrime(number); Assert.Equal(expected, actual); }
[Theory] [InlineData(5)] [InlineData(7)] [InlineData(11)] [InlineData(29)] [InlineData(97)] public void TestIsPrimeReturnsTrueForPrimesGreaterThanThree(int number) { bool expected = true; bool actual = Method_id_379.IsPrime(number); Assert.Equal(expected, actual); }

    }
}
