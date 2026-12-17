using Xunit;

namespace focal.Tests
{
    public class Method_id_341Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestInt2BinZero() { ulong input = 0UL; string expected = new string('0', 64); string actual = Method_id_341.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinOne() { ulong input = 1UL; string expected = new string('0', 63) + "1"; string actual = Method_id_341.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinMaximumValue() { ulong input = ulong.MaxValue; string expected = new string('1', 64); string actual = Method_id_341.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinPowerOfTwo() { ulong input = 2UL; string expected = new string('0', 62) + "10"; string actual = Method_id_341.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinMostSignificantBit() { ulong input = (1UL << 63); string expected = "1" + new string('0', 63); string actual = Method_id_341.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinAllButMostSignificantBit() { ulong input = ulong.MaxValue / 2; string expected = "0" + new string('1', 63); string actual = Method_id_341.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinMixedBits() { ulong input = 42UL; string expected = new string('0', 58) + "101010"; string actual = Method_id_341.Int2Bin(input); Assert.Equal(expected, actual); }

    }
}
