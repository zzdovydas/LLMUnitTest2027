using Xunit;

namespace focal.Tests
{
    public class Method_id_340Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroReturnsAllZeros() { uint input = 0; string expected = new string('0', 32); string result = Method_id_340.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestOneReturnsLastBitSet() { uint input = 1; string expected = new string('0', 31) + "1"; string result = Method_id_340.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestMaxValueReturnsAllOnes() { uint input = uint.MaxValue; string expected = new string('1', 32); string result = Method_id_340.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestMsbOnlyReturnsFirstBitSet() { uint input = 2147483648u; string expected = "1" + new string('0', 31); string result = Method_id_340.Int2Bin(input); Assert.Equal(expected, result); }
[Theory] [InlineData(2u, "00000000000000000000000000000010")] [InlineData(5u, "00000000000000000000000000000101")] [InlineData(10u, "00000000000000000000000000001010")] [InlineData(255u, "00000000000000000000000011111111")] [InlineData(1024u, "00000000000000000000010000000000")] [InlineData(2147483647u, "01111111111111111111111111111111")] public void TestVariousValuesReturnCorrectBinary(uint input, string expected) { string result = Method_id_340.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestResultLengthIsAlways32() { uint input = 123456789; string result = Method_id_340.Int2Bin(input); Assert.Equal(32, result.Length); Assert.Equal(Convert.ToString(123456789, 2).PadLeft(32, '0'), result); }

    }
}
