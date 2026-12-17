using Xunit;

namespace focal.Tests
{
    public class Method_id_431Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBitwiseWithYZeroReturnsZero() { long x = 5; long y = 0; long expected = 0; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestBitwiseWithYOneReturnsX() { long x = 7; long y = 1; long expected = 7; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestBitwiseWithEvenYReturnsCorrectProduct() { long x = 6; long y = 2; long expected = 12; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestBitwiseWithOddYReturnsCorrectProduct() { long x = 10; long y = 5; long expected = 50; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestBitwiseWithNegativeXReturnsCorrectProduct() { long x = -5; long y = 4; long expected = -20; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestBitwiseWithBothZeroReturnsZero() { long x = 0; long y = 0; long expected = 0; long actual = Method_id_431.Bitwise(x, y); Assert.Equal(expected, actual); }

    }
}
