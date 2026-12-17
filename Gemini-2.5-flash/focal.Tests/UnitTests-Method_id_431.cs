using Xunit;

namespace focal.Tests
{
    public class Method_id_431Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroZeroReturnsZero() { long x = 0; long y = 0; long expected = 0; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestPositiveXZeroYReturnsZero() { long x = 5; long y = 0; long expected = 0; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestZeroXPositiveYReturnsZero() { long x = 0; long y = 7; long expected = 0; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestOneOneReturnsOne() { long x = 1; long y = 1; long expected = 1; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestPositiveXPositiveYGeneralCase() { long x = 10; long y = 3; long expected = 30; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestAnotherPositiveXPositiveYGeneralCase() { long x = 7; long y = 10; long expected = 70; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestNegativeXPositiveYReturnsCorrectResult() { long x = -5; long y = 3; long expected = -15; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestLargestPositiveXTimesOneReturnsLargestPositiveX() { long x = long.MaxValue; long y = 1; long expected = long.MaxValue; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestOneTimesLargestPositiveYReturnsLargestPositiveY() { long x = 1; long y = long.MaxValue; long expected = long.MaxValue; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestSmallestNegativeXTimesOneReturnsSmallestNegativeX() { long x = long.MinValue; long y = 1; long expected = long.MinValue; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestOverflowReturnsWrappedValue() { long x = long.MaxValue / 2 + 1; long y = 2; long expected = long.MinValue; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }

    }
}
