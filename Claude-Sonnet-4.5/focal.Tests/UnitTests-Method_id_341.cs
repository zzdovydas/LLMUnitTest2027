using Xunit;

namespace focal.Tests
{
    public class Method_id_341Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestZeroInputReturnsAllZeros() { var result = Method_id_341.Int2Bin(0); Assert.Equal("0000000000000000000000000000000000000000000000000000000000000000", result); }
[Fact] internal void TestOneInputReturnsCorrectBinary() { var result = Method_id_341.Int2Bin(1); Assert.Equal("0000000000000000000000000000000000000000000000000000000000000001", result); }
[Fact] internal void TestMaxValueReturnsAllOnes() { var result = Method_id_341.Int2Bin(ulong.MaxValue); Assert.Equal("1111111111111111111111111111111111111111111111111111111111111111", result); }
[Fact] internal void TestMsbValueReturnsCorrectBinary() { var result = Method_id_341.Int2Bin(9223372036854775808UL); Assert.Equal("1000000000000000000000000000000000000000000000000000000000000000", result); }
[Fact] internal void TestPowerOfTwoReturnsCorrectBinary() { var result = Method_id_341.Int2Bin(256); Assert.Equal("0000000000000000000000000000000000000000000000000000000100000000", result); }
[Fact] internal void TestArbitraryNumberReturnsCorrectBinary() { var result = Method_id_341.Int2Bin(42); Assert.Equal("0000000000000000000000000000000000000000000000000000000000101010", result); }
[Fact] internal void TestAlternatingBitsReturnsCorrectBinary() { var result = Method_id_341.Int2Bin(6148914691236517205UL); Assert.Equal("0101010101010101010101010101010101010101010101010101010101010101", result); }
[Fact] internal void TestMaxValueMinusOneReturnsCorrectBinary() { var result = Method_id_341.Int2Bin(ulong.MaxValue - 1); Assert.Equal("1111111111111111111111111111111111111111111111111111111111111110", result); }
[Fact] internal void TestAllBranchesTakenWithMixedBits() { var result = Method_id_341.Int2Bin(170); Assert.Equal("0000000000000000000000000000000000000000000000000000000010101010", result); }
[Fact] internal void TestLargeValueReturnsCorrectBinary() { var result = Method_id_341.Int2Bin(18446744073709551615UL); Assert.Equal("1111111111111111111111111111111111111111111111111111111111111111", result); }

    }
}
