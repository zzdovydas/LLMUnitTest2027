using Xunit;

namespace focal.Tests
{
    public class Method_id_314Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroStepThrowsArgumentException() { var ex = Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(5, 0)); Assert.Equal("The step cannot be smaller than 1", ex.Message); }
[Fact] public void TestNegativeStepThrowsArgumentException() { var ex = Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(5, -1)); Assert.Equal("The step cannot be smaller than 1", ex.Message); }
[Fact] public void TestStepGreaterThanGroupSizeThrowsArgumentException() { var ex = Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(3, 4)); Assert.Equal("The step cannot be greater than the size of the group", ex.Message); }
[Fact] public void TestSinglePersonReturnsOne() { long result = Method_id_314.FindWinner(1, 1); Assert.Equal(1, result); }
[Theory] [InlineData(5, 2, 3)] [InlineData(7, 3, 4)] [InlineData(4, 4, 2)] [InlineData(3, 3, 2)] [InlineData(10, 1, 10)] [InlineData(41, 3, 31)] public void TestFindWinnerReturnsExpectedPosition(long n, long k, long expected) { long result = Method_id_314.FindWinner(n, k); Assert.Equal(expected, result); }
[Fact] public void TestStepEqualToGroupSizeIsAllowed() { long result = Method_id_314.FindWinner(3, 3); Assert.Equal(2, result); }

    }
}
