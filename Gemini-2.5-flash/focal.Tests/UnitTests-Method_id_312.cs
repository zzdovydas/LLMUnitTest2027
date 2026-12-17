using Xunit;

namespace focal.Tests
{
    public class Method_id_312Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SumOfDivisorsReturnsCorrectSumForPerfectNumberSix() { int number = 6; int expected = 6; int actual = Method_id_312.SumOfDivisors(number); Assert.Equal(expected, actual); }
[Fact] public void SumOfDivisorsReturnsCorrectSumForPerfectNumberTwentyEight() { int number = 28; int expected = 28; int actual = Method_id_312.SumOfDivisors(number); Assert.Equal(expected, actual); }
[Fact] public void SumOfDivisorsReturnsOneForPrimeNumberSeven() { int number = 7; int expected = 1; int actual = Method_id_312.SumOfDivisors(number); Assert.Equal(expected, actual); }
[Fact] public void SumOfDivisorsReturnsCorrectSumForCompositeNumberTwelve() { int number = 12; int expected = 16; int actual = Method_id_312.SumOfDivisors(number); Assert.Equal(expected, actual); }
[Fact] public void SumOfDivisorsReturnsZeroForNumberOne() { int number = 1; int expected = 0; int actual = Method_id_312.SumOfDivisors(number); Assert.Equal(expected, actual); }
[Fact] public void SumOfDivisorsReturnsZeroForNumberZero() { int number = 0; int expected = 0; int actual = Method_id_312.SumOfDivisors(number); Assert.Equal(expected, actual); }
[Fact] public void SumOfDivisorsReturnsZeroForNegativeNumber() { int number = -10; int expected = 0; int actual = Method_id_312.SumOfDivisors(number); Assert.Equal(expected, actual); }

    }
}
