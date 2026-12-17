using Xunit;

namespace focal.Tests
{
    public class Method_id_312Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(6, 6)] [InlineData(28, 28)] [InlineData(12, 16)] [InlineData(10, 8)] [InlineData(7, 1)] [InlineData(2, 1)] void TestSumOfDivisorsReturnsExpected(int number, int expected) { int result = Method_id_312.SumOfDivisors(number); Assert.Equal(expected, result); }
[Theory] [InlineData(1)] [InlineData(0)] [InlineData(-5)] void TestSumOfDivisorsNoIterationReturnsZero(int number) { int result = Method_id_312.SumOfDivisors(number); Assert.Equal(0, result); }
[Fact] void TestSumOfDivisorsPrimeReturnsOne() { int result = Method_id_312.SumOfDivisors(13); Assert.Equal(1, result); }

    }
}
