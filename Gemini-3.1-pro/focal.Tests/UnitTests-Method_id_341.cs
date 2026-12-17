using Xunit;

namespace focal.Tests
{
    public class Method_id_341Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroReturnsAllZeros() { ulong input = 0; string expected = new string('0', 64); string result = Method_id_341.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestMaxValueReturnsAllOnes() { ulong input = ulong.MaxValue; string expected = new string('1', 64); string result = Method_id_341.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestOneReturnsSixtyThreeZerosAndOne() { ulong input = 1; string expected = new string('0', 63) + "1"; string result = Method_id_341.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestMSBReturnsOneAndSixtyThreeZeros() { ulong input = 0x8000000000000000ul; string expected = "1" + new string('0', 63); string result = Method_id_341.Int2Bin(input); Assert.Equal(expected, result); }

    }
}
