using Xunit;

namespace focal.Tests
{
    public class Method_id_339Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void Int2BinZeroInputReturnsAllZeros() { ushort input = 0; string expected = "0000000000000000"; string actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void Int2BinMaxValueReturnsAllOnes() { ushort input = ushort.MaxValue; string expected = "1111111111111111"; string actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void Int2BinOneInputReturnsLSBOne() { ushort input = 1; string expected = "0000000000000001"; string actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void Int2BinMSBOnlyReturnsMSBOne() { ushort input = 32768; string expected = "1000000000000000"; string actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void Int2BinSecondMSBOnlyReturnsSecondMSBOne() { ushort input = 16384; string expected = "0100000000000000"; string actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void Int2BinRandomValue42ReturnsCorrectBinary() { ushort input = 42; string expected = "0000000000101010"; string actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void Int2BinRandomValue12345ReturnsCorrectBinary() { ushort input = 12345; string expected = "0011000000111001"; string actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void Int2BinHalfMaxValueReturnsCorrectBinary() { ushort input = 32767; string expected = "0111111111111111"; string actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }

    }
}
