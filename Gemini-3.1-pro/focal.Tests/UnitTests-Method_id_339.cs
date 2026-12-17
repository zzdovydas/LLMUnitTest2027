using Xunit;

namespace focal.Tests
{
    public class Method_id_339Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroInputReturnsAllZeros() { ushort input = 0; string expected = "0000000000000000"; string actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestMaxValueInputReturnsAllOnes() { ushort input = 65535; string expected = "1111111111111111"; string actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestArbitraryInputReturnsExpectedBinary() { ushort input = 42; string expected = "0000000000101010"; string actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] public void TestMsbValueInputReturnsOneFollowedByZeros() { ushort input = 32768; string expected = "1000000000000000"; string actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }

    }
}
