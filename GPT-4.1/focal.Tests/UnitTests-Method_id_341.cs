using Xunit;

namespace focal.Tests
{
    public class Method_id_341Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestInt2BinWithZeroReturnsAllZeros() { ulong input = 0; string expected = new string('0', 64); string result = Method_id_341.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestInt2BinWithMaxValueReturnsAllOnes() { ulong input = ulong.MaxValue; string expected = new string('1', 64); string result = Method_id_341.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestInt2BinWithOneReturnsCorrectBinary() { ulong input = 1; string expected = new string('0', 63) + "1"; string result = Method_id_341.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestInt2BinWithMSBSet() { ulong input = 1UL << 63; string expected = "1" + new string('0', 63); string result = Method_id_341.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestInt2BinWithAlternateBits() { ulong input = 0xAAAAAAAAAAAAAAAA; string expected = string.Concat(Enumerable.Range(0, 64).Select(i => i % 2 == 0 ? "1" : "0")); string result = Method_id_341.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestInt2BinWithLeastSignificantBitsSet() { ulong input = 3; string expected = new string('0', 62) + "11"; string result = Method_id_341.Int2Bin(input); Assert.Equal(expected, result); }

    }
}
