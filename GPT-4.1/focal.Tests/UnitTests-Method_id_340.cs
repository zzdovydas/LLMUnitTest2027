using Xunit;

namespace focal.Tests
{
    public class Method_id_340Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestInt2BinWithZeroReturnsAllZeros() { var input = 0u; var expected = new string('0', 32); var actual = Method_id_340.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinWithAllOnesReturnsAllOnes() { var input = uint.MaxValue; var expected = new string('1', 32); var actual = Method_id_340.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinWithSingleBitSetMSB() { var input = 0x80000000u; var expected = "10000000000000000000000000000000"; var actual = Method_id_340.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinWithSingleBitSetLSB() { var input = 1u; var expected = "00000000000000000000000000000001"; var actual = Method_id_340.Int2Bin(input); Assert.Equal(expected, actual); }
[Theory] [InlineData(10u, "00000000000000000000000000001010")] [InlineData(255u, "00000000000000000000000011111111")] [InlineData(4294967294u, "11111111111111111111111111111110")] public void TestInt2BinWithTypicalValues(uint input, string expected) { var actual = Method_id_340.Int2Bin(input); Assert.Equal(expected, actual); }

    }
}
