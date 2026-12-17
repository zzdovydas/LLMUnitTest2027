using Xunit;

namespace focal.Tests
{
    public class Method_id_339Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroReturnsAllZeros() { ushort input = 0; string result = Method_id_339.Int2Bin(input); Assert.Equal("0000000000000000", result); }
[Fact] public void TestOneReturnsSingleTrailingOne() { ushort input = 1; string result = Method_id_339.Int2Bin(input); Assert.Equal("0000000000000001", result); }
[Fact] public void TestMaxValueReturnsAllOnes() { ushort input = ushort.MaxValue; string result = Method_id_339.Int2Bin(input); Assert.Equal("1111111111111111", result); }
[Fact] public void TestMsbOnlyReturnsLeadingOne() { ushort input = 32768; string result = Method_id_339.Int2Bin(input); Assert.Equal("1000000000000000", result); }
[Theory] [InlineData((ushort)2, "0000000000000010")] [InlineData((ushort)5, "0000000000000101")] [InlineData((ushort)10, "0000000000001010")] [InlineData((ushort)255, "0000000011111111")] [InlineData((ushort)256, "0000000100000000")] [InlineData((ushort)43690, "1010101010101010")] [InlineData((ushort)21845, "0101010101010101")] [InlineData((ushort)32767, "0111111111111111")] public void TestVariousInputsReturnExpectedBinary(ushort input, string expected) { string result = Method_id_339.Int2Bin(input); Assert.Equal(expected, result); }
[Fact] public void TestResultLengthIsAlwaysSixteen() { ushort input = 12345; string result = Method_id_339.Int2Bin(input); Assert.Equal(16, result.Length); Assert.Equal(Convert.ToString(12345, 2).PadLeft(16, '0'), result); }

    }
}
