using Xunit;

namespace focal.Tests
{
    public class Method_id_379Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(int.MinValue)] [InlineData(-5)] [InlineData(0)] [InlineData(1)] public void TestNumberLessThanOrEqualToOneReturnsFalse(int number) { var result = Method_id_379.IsPrime(number); Assert.False(result); }
[Theory] [InlineData(2)] [InlineData(3)] public void TestNumberTwoOrThreeReturnsTrue(int number) { var result = Method_id_379.IsPrime(number); Assert.True(result); }
[Theory] [InlineData(4)] [InlineData(6)] [InlineData(9)] [InlineData(15)] [InlineData(100)] public void TestNumberDivisibleByTwoOrThreeReturnsFalse(int number) { var result = Method_id_379.IsPrime(number); Assert.False(result); }
[Theory] [InlineData(25)] [InlineData(35)] [InlineData(49)] [InlineData(55)] [InlineData(77)] [InlineData(121)] public void TestCompositeNumberFoundInLoopReturnsFalse(int number) { var result = Method_id_379.IsPrime(number); Assert.False(result); }
[Theory] [InlineData(5)] [InlineData(7)] [InlineData(11)] [InlineData(13)] [InlineData(29)] [InlineData(97)] [InlineData(7919)] [InlineData(2147483647)] public void TestPrimeNumbersReturnTrue(int number) { var result = Method_id_379.IsPrime(number); Assert.True(result); }

    }
}
