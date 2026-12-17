using Xunit;

namespace focal.Tests
{
    public class Method_id_431Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestBothZeroReturnsZero() { long x = 0; long y = 0; long result = Method_id_431.Bitwise(x, y); Assert.Equal(0, result); }
[Fact] internal void TestXZeroYNonZeroReturnsZero() { long x = 0; long y = 5; long result = Method_id_431.Bitwise(x, y); Assert.Equal(0, result); }
[Fact] internal void TestXNonZeroYZeroReturnsZero() { long x = 7; long y = 0; long result = Method_id_431.Bitwise(x, y); Assert.Equal(0, result); }
[Fact] internal void TestPositiveNumbersReturnsProduct() { long x = 5; long y = 3; long result = Method_id_431.Bitwise(x, y); Assert.Equal(15, result); }
[Fact] internal void TestYIsOneReturnsX() { long x = 42; long y = 1; long result = Method_id_431.Bitwise(x, y); Assert.Equal(42, result); }
[Fact] internal void TestXIsOneReturnsY() { long x = 1; long y = 100; long result = Method_id_431.Bitwise(x, y); Assert.Equal(100, result); }
[Fact] internal void TestLargeNumbersReturnsProduct() { long x = 123; long y = 456; long result = Method_id_431.Bitwise(x, y); Assert.Equal(56088, result); }
[Fact] internal void TestPowerOfTwoMultiplier() { long x = 8; long y = 16; long result = Method_id_431.Bitwise(x, y); Assert.Equal(128, result); }
[Fact] internal void TestYWithAllBitsSet() { long x = 3; long y = 7; long result = Method_id_431.Bitwise(x, y); Assert.Equal(21, result); }
[Fact] internal void TestYWithSingleBitSet() { long x = 10; long y = 8; long result = Method_id_431.Bitwise(x, y); Assert.Equal(80, result); }
[Fact] internal void TestMultipleIterationsOfLoop() { long x = 17; long y = 23; long result = Method_id_431.Bitwise(x, y); Assert.Equal(391, result); }

    }
}
