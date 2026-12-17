using Xunit;

namespace focal.Tests
{
    public class Method_id_340Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestZeroInputReturnsAllZeros() { var result = Method_id_340.Int2Bin(0); Assert.Equal("00000000000000000000000000000000", result); }
[Fact] internal void TestMaxValueInputReturnsAllOnes() { var result = Method_id_340.Int2Bin(uint.MaxValue); Assert.Equal("11111111111111111111111111111111", result); }
[Fact] internal void TestOneInputReturnsCorrectBinary() { var result = Method_id_340.Int2Bin(1); Assert.Equal("00000000000000000000000000000001", result); }
[Fact] internal void TestTwoInputReturnsCorrectBinary() { var result = Method_id_340.Int2Bin(2); Assert.Equal("00000000000000000000000000000010", result); }
[Fact] internal void TestPowerOfTwoInputReturnsCorrectBinary() { var result = Method_id_340.Int2Bin(128); Assert.Equal("00000000000000000000000010000000", result); }
[Fact] internal void TestMsbValueInputReturnsCorrectBinary() { var result = Method_id_340.Int2Bin(2147483648); Assert.Equal("10000000000000000000000000000000", result); }
[Fact] internal void TestArbitraryValueInputReturnsCorrectBinary() { var result = Method_id_340.Int2Bin(255); Assert.Equal("00000000000000000000000011111111", result); }
[Fact] internal void TestMixedBitsInputReturnsCorrectBinary() { var result = Method_id_340.Int2Bin(42); Assert.Equal("00000000000000000000000000101010", result); }
[Fact] internal void TestAlternatingBitsInputReturnsCorrectBinary() { var result = Method_id_340.Int2Bin(2863311530); Assert.Equal("10101010101010101010101010101010", result); }
[Fact] internal void TestLargeValueInputReturnsCorrectBinary() { var result = Method_id_340.Int2Bin(4294967294); Assert.Equal("11111111111111111111111111111110", result); }

    }
}
