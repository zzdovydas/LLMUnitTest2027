using Xunit;

namespace focal.Tests
{
    public class Method_id_341Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroReturnsAllZeros() { ulong input = 0; string expected = new string('0', 64); string result = Method_id_341.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestOneReturnsLastBitSet() { ulong input = 1; string expected = new string('0', 63) + "1"; string result = Method_id_341.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestMaxValueReturnsAllOnes() { ulong input = ulong.MaxValue; string expected = new string('1', 64); string result = Method_id_341.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestMostSignificantBitOnly() { ulong input = ulong.MaxValue / 2 + 1; string expected = "1" + new string('0', 63); string result = Method_id_341.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestMaxValueOfLongReturnsLeadingZeroThenOnes() { ulong input = (ulong)long.MaxValue; string expected = "0" + new string('1', 63); string result = Method_id_341.Int2Bin(input); Assert.Equal(expected, result); }
[Theory] [InlineData(2UL, 2)] [InlineData(5UL, 3)] [InlineData(10UL, 4)] [InlineData(255UL, 8)] public void TestSmallValuesMatchConvertToString(ulong input, int bits) { string expected = Convert.ToString((long)input, 2).PadLeft(64, '0'); string result = Method_id_341.Int2Bin(input); Assert.Equal(64, result.Length); Assert.Equal(expected, result); }
[Fact] public void TestAlternatingBitsPattern() { ulong input = 0xAAAAAAAAAAAAAAAAUL; string expected = string.Concat(Enumerable.Repeat("10", 32)); string result = Method_id_341.Int2Bin(input); Assert.Equal(expected, result); }

    }
}
