using Xunit;

namespace focal.Tests
{
    public class Method_id_340Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestZeroReturnsThirtyTwoZeroes()
{
    uint input = 0u;
    string expected = "00000000000000000000000000000000";
    string actual = Method_id_340.Int2Bin(input);
    Assert.Equal(expected, actual);
}
[Fact]
void TestMaximumValueReturnsThirtyTwoOnes()
{
    uint input = uint.MaxValue;
    string expected = "11111111111111111111111111111111";
    string actual = Method_id_340.Int2Bin(input);
    Assert.Equal(expected, actual);
}
[Fact]
void TestMostSignificantBitReturnsOneFollowedByZeroes()
{
    uint input = 0x80000000u;
    string expected = "10000000000000000000000000000000";
    string actual = Method_id_340.Int2Bin(input);
    Assert.Equal(expected, actual);
}
[Fact]
void TestAllLowerBitsSetReturnsLeadingZeroFollowedByOnes()
{
    uint input = 0x7FFFFFFFu;
    string expected = "01111111111111111111111111111111";
    string actual = Method_id_340.Int2Bin(input);
    Assert.Equal(expected, actual);
}
[Fact]
void TestLeastSignificantBitReturnsTrailingOne()
{
    uint input = 1u;
    string expected = "00000000000000000000000000000001";
    string actual = Method_id_340.Int2Bin(input);
    Assert.Equal(expected, actual);
}
[Fact]
void TestAlternatingHighBitsReturnsAlternatingBinaryDigits()
{
    uint input = 0xAAAAAAAAu;
    string expected = "10101010101010101010101010101010";
    string actual = Method_id_340.Int2Bin(input);
    Assert.Equal(expected, actual);
}
[Fact]
void TestAlternatingLowBitsReturnsAlternatingBinaryDigits()
{
    uint input = 0x55555555u;
    string expected = "01010101010101010101010101010101";
    string actual = Method_id_340.Int2Bin(input);
    Assert.Equal(expected, actual);
}
[Fact]
void TestMixedBitsReturnExpectedThirtyTwoBitRepresentation()
{
    uint input = 0xF0F00F0Fu;
    string expected = "11110000111100000000111100001111";
    string actual = Method_id_340.Int2Bin(input);
    Assert.Equal(expected, actual);
}

    }
}
