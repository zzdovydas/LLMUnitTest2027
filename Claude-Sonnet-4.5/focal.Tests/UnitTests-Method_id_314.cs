using Xunit;

namespace focal.Tests
{
    public class Method_id_314Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestKEqualZeroThrowsArgumentException() { var exception = Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(5, 0)); Assert.Equal("The step cannot be smaller than 1", exception.Message); }
[Fact] internal void TestKNegativeThrowsArgumentException() { var exception = Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(5, -1)); Assert.Equal("The step cannot be smaller than 1", exception.Message); }
[Fact] internal void TestKGreaterThanNThrowsArgumentException() { var exception = Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(5, 6)); Assert.Equal("The step cannot be greater than the size of the group", exception.Message); }
[Fact] internal void TestKGreaterThanNByLargeMarginThrowsArgumentException() { var exception = Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(3, 10)); Assert.Equal("The step cannot be greater than the size of the group", exception.Message); }
[Fact] internal void TestNEqualsOneKEqualsOne() { long result = Method_id_314.FindWinner(1, 1); Assert.Equal(1, result); }
[Fact] internal void TestNEqualsTwoKEqualsOne() { long result = Method_id_314.FindWinner(2, 1); Assert.Equal(2, result); }
[Fact] internal void TestNEqualsTwoKEqualsTwo() { long result = Method_id_314.FindWinner(2, 2); Assert.Equal(1, result); }
[Fact] internal void TestNEqualsThreeKEqualsTwo() { long result = Method_id_314.FindWinner(3, 2); Assert.Equal(3, result); }
[Fact] internal void TestNEqualsFiveKEqualsTwo() { long result = Method_id_314.FindWinner(5, 2); Assert.Equal(3, result); }
[Fact] internal void TestNEqualsSevenKEqualsThree() { long result = Method_id_314.FindWinner(7, 3); Assert.Equal(4, result); }
[Fact] internal void TestNEqualsTenKEqualsFour() { long result = Method_id_314.FindWinner(10, 4); Assert.Equal(5, result); }
[Fact] internal void TestKEqualsN() { long result = Method_id_314.FindWinner(5, 5); Assert.Equal(2, result); }
[Fact] internal void TestLargeN() { long result = Method_id_314.FindWinner(1000, 3); Assert.True(result >= 1 && result <= 1000); }
[Fact] internal void TestNEqualsOneHundredKEqualsOne() { long result = Method_id_314.FindWinner(100, 1); Assert.Equal(100, result); }

    }
}
