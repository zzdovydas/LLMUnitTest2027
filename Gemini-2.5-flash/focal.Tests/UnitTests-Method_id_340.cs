using Xunit;

namespace focal.Tests
{
    public class Method_id_340Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestInt2BinZeroInputReturnsAllZeros() { string expected = "00000000000000000000000000000000"; uint input = 0; string actual; actual = Method_id_340.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinOneInputReturnsCorrectBinary() { string expected = "00000000000000000000000000000001"; uint input = 1; string actual; actual = Method_id_340.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinSmallPositiveInputReturnsCorrectBinary() { string expected = "00000000000000000000000000000101"; uint input = 5; string actual; actual = Method_id_340.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinMaxValueInputReturnsAllOnes() { string expected = "11111111111111111111111111111111"; uint input = uint.MaxValue; string actual; actual = Method_id_340.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinMsbSetInputReturnsCorrectBinary() { string expected = "10000000000000000000000000000000"; uint input = 2147483648; string actual; actual = Method_id_340.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestInt2BinMsbNotSetAllOthersSetInputReturnsCorrectBinary() { string expected = "01111111111111111111111111111111"; uint input = 2147483647; string actual; actual = Method_id_340.Int2Bin(input); Assert.Equal(expected, actual); }

    }
}
