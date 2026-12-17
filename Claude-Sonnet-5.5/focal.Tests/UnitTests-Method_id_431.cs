using Xunit;

namespace focal.Tests
{
    public class Method_id_431Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestYZeroReturnsZero() { long x = 5; long y = 0; long result = Method_id_431.Bitwise(x, y); Assert.Equal(0L, result); }
[Fact] public void TestXZeroReturnsZero() { long x = 0; long y = 7; long result = Method_id_431.Bitwise(x, y); Assert.Equal(0L, result); }
[Fact] public void TestYOneReturnsX() { long x = 9; long y = 1; long result = Method_id_431.Bitwise(x, y); Assert.Equal(9L, result); }
[Fact] public void TestYEvenPowerOfTwoShiftsX() { long x = 3; long y = 8; long result = Method_id_431.Bitwise(x, y); Assert.Equal(24L, result); }
[Fact] public void TestYOddMultipleBitsSet() { long x = 6; long y = 7; long result = Method_id_431.Bitwise(x, y); Assert.Equal(42L, result); }
[Fact] public void TestRegularMultiplication() { long x = 13; long y = 11; long result = Method_id_431.Bitwise(x, y); Assert.Equal(143L, result); }
[Fact] public void TestNegativeXPositiveY() { long x = -4; long y = 5; long result = Method_id_431.Bitwise(x, y); Assert.Equal(-20L, result); }
[Fact] public void TestLargeValues() { long x = 123456; long y = 654321; long result = Method_id_431.Bitwise(x, y); Assert.Equal(123456L * 654321L, result); }
[Theory] [InlineData(1, 1, 1)] [InlineData(2, 3, 6)] [InlineData(10, 10, 100)] [InlineData(0, 0, 0)] [InlineData(-3, 3, -9)] public void TestBitwiseTheory(long x, long y, long expected) { long result = Method_id_431.Bitwise(x, y); Assert.Equal(expected, result); }

    }
}
