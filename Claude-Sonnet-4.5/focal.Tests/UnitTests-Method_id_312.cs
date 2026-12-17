using Xunit;

namespace focal.Tests
{
    public class Method_id_312Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNumberOneReturnsZero() { int result = Method_id_312.SumOfDivisors(1); Assert.Equal(0, result); }
[Fact] internal void TestNumberTwoReturnsOne() { int result = Method_id_312.SumOfDivisors(2); Assert.Equal(1, result); }
[Fact] internal void TestNumberSixReturnsSix() { int result = Method_id_312.SumOfDivisors(6); Assert.Equal(6, result); }
[Fact] internal void TestNumberTwelveReturnsSixteen() { int result = Method_id_312.SumOfDivisors(12); Assert.Equal(16, result); }
[Fact] internal void TestNumberTwentyEightReturnsTwentyEight() { int result = Method_id_312.SumOfDivisors(28); Assert.Equal(28, result); }
[Fact] internal void TestPrimeNumberSevenReturnsOne() { int result = Method_id_312.SumOfDivisors(7); Assert.Equal(1, result); }
[Fact] internal void TestPrimeNumberThirteenReturnsOne() { int result = Method_id_312.SumOfDivisors(13); Assert.Equal(1, result); }
[Fact] internal void TestNumberFifteenReturnsNine() { int result = Method_id_312.SumOfDivisors(15); Assert.Equal(9, result); }
[Fact] internal void TestNumberTwentyReturnsTwentyTwo() { int result = Method_id_312.SumOfDivisors(20); Assert.Equal(22, result); }
[Fact] internal void TestNumberThreeReturnsOne() { int result = Method_id_312.SumOfDivisors(3); Assert.Equal(1, result); }
[Fact] internal void TestNumberFourReturnsThree() { int result = Method_id_312.SumOfDivisors(4); Assert.Equal(3, result); }
[Fact] internal void TestNumberZeroReturnsZero() { int result = Method_id_312.SumOfDivisors(0); Assert.Equal(0, result); }
[Fact] internal void TestNegativeNumberReturnsZero() { int result = Method_id_312.SumOfDivisors(-5); Assert.Equal(0, result); }

    }
}
