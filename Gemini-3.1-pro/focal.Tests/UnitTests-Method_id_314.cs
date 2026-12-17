using Xunit;

namespace focal.Tests
{
    public class Method_id_314Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestStepZeroThrowsArgumentException() { long n = 5; long k = 0; Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(n, k)); }
[Fact] public void TestStepNegativeThrowsArgumentException() { long n = 5; long k = -1; Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(n, k)); }
[Fact] public void TestStepGreaterThanGroupSizeThrowsArgumentException() { long n = 3; long k = 4; Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(n, k)); }
[Fact] public void TestValidInputReturnsCorrectWinner() { long n = 5; long k = 2; long expected = 3; long actual = Method_id_314.FindWinner(n, k); Assert.Equal(expected, actual); }
[Fact] public void TestGroupSizeOneStepOneReturnsOne() { long n = 1; long k = 1; long expected = 1; long actual = Method_id_314.FindWinner(n, k); Assert.Equal(expected, actual); }
[Fact] public void TestValidInputSevenThreeReturnsFour() { long n = 7; long k = 3; long expected = 4; long actual = Method_id_314.FindWinner(n, k); Assert.Equal(expected, actual); }

    }
}
