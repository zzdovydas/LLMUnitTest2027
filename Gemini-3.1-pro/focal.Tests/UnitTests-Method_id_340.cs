using Xunit;

namespace focal.Tests
{
    public class Method_id_340Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestInt2BinZeroReturnsAllZeros() { uint input = 0; string expected = "00000000000000000000000000000000"; string actual = Method_id_340.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinMaxValueReturnsAllOnes() { uint input = uint.MaxValue; string expected = "11111111111111111111111111111111"; string actual = Method_id_340.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinOneReturnsCorrectBinary() { uint input = 1; string expected = "00000000000000000000000000000001"; string actual = Method_id_340.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinMsbReturnsCorrectBinary() { uint input = 2147483648; string expected = "10000000000000000000000000000000"; string actual = Method_id_340.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinArbitraryNumberReturnsCorrectBinary() { uint input = 42; string expected = "00000000000000000000000000101010"; string actual = Method_id_340.Int2Bin(input); Assert.Equal(expected, actual); }

    }
}
