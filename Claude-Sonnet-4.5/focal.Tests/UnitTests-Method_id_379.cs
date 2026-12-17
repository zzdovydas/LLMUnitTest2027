using Xunit;

namespace focal.Tests
{
    public class Method_id_379Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNumberLessThanOrEqualToOneReturnsFalse() { var result = Method_id_379.IsPrime(0); Assert.False(result); }
[Fact] internal void TestNumberEqualToOneReturnsFalse() { var result = Method_id_379.IsPrime(1); Assert.False(result); }
[Fact] internal void TestNumberEqualToTwoReturnsTrue() { var result = Method_id_379.IsPrime(2); Assert.True(result); }
[Fact] internal void TestNumberEqualToThreeReturnsTrue() { var result = Method_id_379.IsPrime(3); Assert.True(result); }
[Fact] internal void TestNumberDivisibleByTwoReturnsFalse() { var result = Method_id_379.IsPrime(4); Assert.False(result); }
[Fact] internal void TestNumberDivisibleByThreeReturnsFalse() { var result = Method_id_379.IsPrime(9); Assert.False(result); }
[Fact] internal void TestPrimeNumberFiveReturnsTrue() { var result = Method_id_379.IsPrime(5); Assert.True(result); }
[Fact] internal void TestPrimeNumberSevenReturnsTrue() { var result = Method_id_379.IsPrime(7); Assert.True(result); }
[Fact] internal void TestCompositeNumberDivisibleByFiveReturnsFalse() { var result = Method_id_379.IsPrime(25); Assert.False(result); }
[Fact] internal void TestCompositeNumberDivisibleBySevenReturnsFalse() { var result = Method_id_379.IsPrime(49); Assert.False(result); }
[Fact] internal void TestPrimeNumberElevenReturnsTrue() { var result = Method_id_379.IsPrime(11); Assert.True(result); }
[Fact] internal void TestPrimeNumberThirteenReturnsTrue() { var result = Method_id_379.IsPrime(13); Assert.True(result); }
[Fact] internal void TestCompositeNumberWithLoopReturnsFalse() { var result = Method_id_379.IsPrime(35); Assert.False(result); }
[Fact] internal void TestLargePrimeNumberReturnsTrue() { var result = Method_id_379.IsPrime(97); Assert.True(result); }
[Fact] internal void TestLargeCompositeNumberReturnsFalse() { var result = Method_id_379.IsPrime(100); Assert.False(result); }
[Fact] internal void TestNegativeNumberReturnsFalse() { var result = Method_id_379.IsPrime(-5); Assert.False(result); }
[Fact] internal void TestCompositeNumberDivisibleByIPlusTwoReturnsFalse() { var result = Method_id_379.IsPrime(77); Assert.False(result); }

    }
}
