using Xunit;

namespace focal.Tests
{
    public class Method_id_314Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(1, 1, 1)] [InlineData(5, 2, 3)] [InlineData(7, 3, 4)] public void TestValidInputReturnsCorrectWinner(long n, long k, long expected) { var result = Method_id_314.FindWinner(n, k); Assert.Equal(expected, result); }
[Fact] public void TestStepLessThanOrEqualToZeroThrowsArgumentException() { var ex = Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(5, 0)); Assert.Equal("The step cannot be smaller than 1", ex.Message); }
[Fact] public void TestStepGreaterThanNThrowsArgumentException() { var ex = Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(3, 4)); Assert.Equal("The step cannot be greater than the size of the group", ex.Message); }

    }
}
