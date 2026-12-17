using Xunit;

namespace focal.Tests
{
    public class Method_id_339Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestMinValueReturnsAllZeros() { var result = Method_id_339.Int2Bin(0); Assert.Equal("0000000000000000", result); }
[Fact] internal void TestMaxValueReturnsAllOnes() { var result = Method_id_339.Int2Bin(ushort.MaxValue); Assert.Equal("1111111111111111", result); }
[Fact] internal void TestOneReturnsCorrectBinary() { var result = Method_id_339.Int2Bin(1); Assert.Equal("0000000000000001", result); }
[Fact] internal void TestTwoReturnsCorrectBinary() { var result = Method_id_339.Int2Bin(2); Assert.Equal("0000000000000010", result); }
[Fact] internal void TestPowerOfTwoReturnsCorrectBinary() { var result = Method_id_339.Int2Bin(128); Assert.Equal("0000000010000000", result); }
[Fact] internal void TestMsbValueReturnsCorrectBinary() { var result = Method_id_339.Int2Bin(32768); Assert.Equal("1000000000000000", result); }
[Fact] internal void TestMiddleValueReturnsCorrectBinary() { var result = Method_id_339.Int2Bin(255); Assert.Equal("0000000011111111", result); }
[Fact] internal void TestAlternatingBitsReturnsCorrectBinary() { var result = Method_id_339.Int2Bin(43690); Assert.Equal("1010101010101010", result); }
[Fact] internal void TestMaxMinusOneReturnsCorrectBinary() { var result = Method_id_339.Int2Bin(65534); Assert.Equal("1111111111111110", result); }
[Theory] [InlineData(15, "0000000000001111")] [InlineData(256, "0000000100000000")] [InlineData(1024, "0000010000000000")] internal void TestVariousInputsReturnCorrectBinary(ushort input, string expected) { var result = Method_id_339.Int2Bin(input); Assert.Equal(expected, result); }

    }
}
