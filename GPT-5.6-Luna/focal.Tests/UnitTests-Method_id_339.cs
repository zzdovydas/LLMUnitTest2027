using Xunit;

namespace focal.Tests
{
    public class Method_id_339Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestZeroReturnsSixteenZeroes() { var input = (ushort)0; var expected = "0000000000000000"; var actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] void TestMaximumValueReturnsSixteenOnes() { var input = ushort.MaxValue; var expected = "1111111111111111"; var actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] void TestMostSignificantBitReturnsOneFollowedByZeroes() { var input = (ushort)32768; var expected = "1000000000000000"; var actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] void TestLeastSignificantBitReturnsFifteenZeroesAndOne() { var input = (ushort)1; var expected = "0000000000000001"; var actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] void TestAlternatingBitsStartingWithOneReturnsExpectedBinaryString() { var input = (ushort)43690; var expected = "1010101010101010"; var actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }
[Fact] void TestAlternatingBitsStartingWithZeroReturnsExpectedBinaryString() { var input = (ushort)21845; var expected = "0101010101010101"; var actual = Method_id_339.Int2Bin(input); Assert.Equal(expected, actual); }

    }
}
