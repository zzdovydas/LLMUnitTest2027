using Xunit;

namespace focal.Tests
{
    public class Method_id_379Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(-10)] [InlineData(-1)] [InlineData(0)] [InlineData(1)] public void TestNumberLessThanOrEqualToOneReturnsFalse(int number) { var result = Method_id_379.IsPrime(number); Assert.False(result); }
[Theory] [InlineData(2)] [InlineData(3)] public void TestTwoAndThreeReturnTrue(int number) { var result = Method_id_379.IsPrime(number); Assert.True(result); }
[Theory] [InlineData(4)] [InlineData(6)] [InlineData(9)] [InlineData(12)] [InlineData(15)] [InlineData(21)] public void TestDivisibleByTwoOrThreeReturnsFalse(int number) { var result = Method_id_379.IsPrime(number); Assert.False(result); }
[Fact] public void TestPrimeNumberGreaterThanThreeReturnsTrue() { var result = Method_id_379.IsPrime(5); Assert.True(result); }
[Theory] [InlineData(25)] [InlineData(49)] [InlineData(35)] public void TestNotPrimeGreaterThanThreeChecksOtherDivisors(int number) { var result = Method_id_379.IsPrime(number); Assert.False(result); }
[Fact] public void TestPrimeLargeNumberReturnsTrue() { var result = Method_id_379.IsPrime(97); Assert.True(result); }

    }
}
