using Xunit;

namespace focal.Tests
{
    public class Method_id_431Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestZeroMultiplierReturnsZero() { long x = 123456789L; long y = 0L; long result = Method_id_431.Bitwise(x, y); Assert.Equal(0L, result); }
[Fact] void TestOneMultiplierReturnsOriginalValue() { long x = -123456789L; long y = 1L; long result = Method_id_431.Bitwise(x, y); Assert.Equal(x, result); }
[Fact] void TestEvenMultiplierProcessesZeroBitThenOneBit() { long x = 7L; long y = 2L; long result = Method_id_431.Bitwise(x, y); Assert.Equal(14L, result); }
[Fact] void TestMultipleBitsReturnsProduct() { long x = 3L; long y = 13L; long result = Method_id_431.Bitwise(x, y); Assert.Equal(39L, result); }
[Fact] void TestZeroMultiplicandReturnsZeroForMaximumMultiplier() { long x = 0L; long y = long.MaxValue; long result = Method_id_431.Bitwise(x, y); Assert.Equal(0L, result); }
[Fact] void TestMaximumNonnegativeMultiplierReturnsExpectedValue() { long x = 1L; long y = long.MaxValue; long result = Method_id_431.Bitwise(x, y); Assert.Equal(long.MaxValue, result); }
[Fact] void TestNegativeMultiplicandReturnsNegativeProduct() { long x = -7L; long y = 13L; long result = Method_id_431.Bitwise(x, y); Assert.Equal(-91L, result); }
[Fact] void TestPositiveOverflowWrapsAsLongArithmetic() { long x = long.MaxValue; long y = 2L; long expected = unchecked(long.MaxValue * 2L); long result = Method_id_431.Bitwise(x, y); Assert.Equal(expected, result); }
[Fact] void TestMinimumMultiplicandWithEvenMultiplierReturnsZero() { long x = long.MinValue; long y = 2L; long result = Method_id_431.Bitwise(x, y); Assert.Equal(0L, result); }

    }
}
