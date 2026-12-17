using Xunit;

namespace focal.Tests
{
    public class Method_id_341Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestZeroReturnsSixtyFourZeros() { ulong input = 0UL; string expected = new string('0', 64); string actual = Method_id_341.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] void TestMaximumValueReturnsSixtyFourOnes() { ulong input = ulong.MaxValue; string expected = new string('1', 64); string actual = Method_id_341.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] void TestMostSignificantBitReturnsLeadingOne() { ulong input = 1UL << 63; string expected = "1" + new string('0', 63); string actual = Method_id_341.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] void TestLeastSignificantBitReturnsTrailingOne() { ulong input = 1UL; string expected = new string('0', 63) + "1"; string actual = Method_id_341.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] void TestAlternatingBitsReturnAlternatingBinary() { ulong input = 0xAAAAAAAAAAAAAAAAUL; string expected = "1010101010101010" + "1010101010101010" + "1010101010101010" + "1010101010101010"; string actual = Method_id_341.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] void TestAllBitsExceptLeastSignificantReturnExpectedBinary() { ulong input = ulong.MaxValue - 1UL; string expected = "1111111111111111" + "1111111111111111" + "1111111111111111" + "1111111111111110"; string actual = Method_id_341.Int2Bin(input); Assert.Equal(expected, actual); }

    }
}
