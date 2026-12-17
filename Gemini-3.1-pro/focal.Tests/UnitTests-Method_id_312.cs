using Xunit;

namespace focal.Tests
{
    public class Method_id_312Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SumOfDivisorsReturnsCorrectSumForCompositeNumber() { int number = 12; int expected = 16; int result = Method_id_312.SumOfDivisors(number); Assert.Equal(expected, result); }
[Fact] public void SumOfDivisorsReturnsOneForPrimeNumber() { int number = 7; int expected = 1; int result = Method_id_312.SumOfDivisors(number); Assert.Equal(expected, result); }
[Fact] public void SumOfDivisorsReturnsZeroForZero() { int number = 0; int expected = 0; int result = Method_id_312.SumOfDivisors(number); Assert.Equal(expected, result); }
[Fact] public void SumOfDivisorsReturnsZeroForNegativeNumber() { int number = -5; int expected = 0; int result = Method_id_312.SumOfDivisors(number); Assert.Equal(expected, result); }
[Fact] public void SumOfDivisorsReturnsZeroForOne() { int number = 1; int expected = 0; int result = Method_id_312.SumOfDivisors(number); Assert.Equal(expected, result); }

    }
}
