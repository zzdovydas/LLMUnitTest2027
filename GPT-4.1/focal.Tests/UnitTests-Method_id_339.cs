using Xunit;

namespace focal.Tests
{
    public class Method_id_339Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestInt2BinWithZeroReturnsAllZeros() { ushort input = 0; var result = Method_id_339.Int2Bin(input); Assert.Equal("0000000000000000", result); }
[Fact] public void TestInt2BinWithMaxValueReturnsAllOnes() { ushort input = ushort.MaxValue; var result = Method_id_339.Int2Bin(input); Assert.Equal("1111111111111111", result); }
[Fact] public void TestInt2BinWithSingleBitSetReturnsCorrectBinary() { ushort input = 1; var result = Method_id_339.Int2Bin(input); Assert.Equal("0000000000000001", result); }
[Fact] public void TestInt2BinWithAlternatingBits() { ushort input = 0b1010101010101010; var result = Method_id_339.Int2Bin(input); Assert.Equal("1010101010101010", result); }
[Fact] public void TestInt2BinWithHighBitOnly() { ushort input = 0b1000000000000000; var result = Method_id_339.Int2Bin(input); Assert.Equal("1000000000000000", result); }
[Fact] public void TestInt2BinWithLowBitOnly() { ushort input = 0b0000000000000001; var result = Method_id_339.Int2Bin(input); Assert.Equal("0000000000000001", result); }

    }
}
