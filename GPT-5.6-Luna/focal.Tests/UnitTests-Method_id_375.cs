using Xunit;

namespace focal.Tests
{
    public class Method_id_375Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestZeroReturnsNegativeOne()
{
    var input = 0;
    var actual = Method_id_375.CalcBase2LogFloor(input);
    Assert.Equal(-1, actual);
}
[Theory]
[InlineData(1, 0)]
[InlineData(2, 1)]
[InlineData(4, 2)]
[InlineData(8, 3)]
[InlineData(16, 4)]
[InlineData(32, 5)]
[InlineData(64, 6)]
[InlineData(128, 7)]
[InlineData(256, 8)]
[InlineData(512, 9)]
[InlineData(1024, 10)]
[InlineData(2048, 11)]
[InlineData(4096, 12)]
[InlineData(8192, 13)]
[InlineData(16384, 14)]
[InlineData(32768, 15)]
[InlineData(65536, 16)]
[InlineData(131072, 17)]
[InlineData(262144, 18)]
[InlineData(524288, 19)]
[InlineData(1048576, 20)]
[InlineData(2097152, 21)]
[InlineData(4194304, 22)]
[InlineData(8388608, 23)]
[InlineData(16777216, 24)]
[InlineData(33554432, 25)]
[InlineData(67108864, 26)]
[InlineData(134217728, 27)]
[InlineData(268435456, 28)]
[InlineData(536870912, 29)]
[InlineData(1073741824, 30)]
void TestPowersOfTwoReturnTheirExponent(int input, int expected)
{
    var actual = Method_id_375.CalcBase2LogFloor(input);
    Assert.Equal(expected, actual);
}
[Theory]
[InlineData(3, 1)]
[InlineData(5, 2)]
[InlineData(7, 2)]
[InlineData(9, 3)]
[InlineData(15, 3)]
[InlineData(17, 4)]
[InlineData(31, 4)]
[InlineData(33, 5)]
[InlineData(63, 5)]
[InlineData(65, 6)]
[InlineData(127, 6)]
[InlineData(129, 7)]
[InlineData(255, 7)]
[InlineData(257, 8)]
[InlineData(511, 8)]
[InlineData(513, 9)]
[InlineData(1023, 9)]
[InlineData(1025, 10)]
[InlineData(2047, 10)]
[InlineData(2049, 11)]
[InlineData(4095, 11)]
[InlineData(4097, 12)]
[InlineData(8191, 12)]
[InlineData(8193, 13)]
[InlineData(16383, 13)]
[InlineData(16385, 14)]
[InlineData(32767, 14)]
[InlineData(32769, 15)]
[InlineData(65535, 15)]
[InlineData(65537, 16)]
[InlineData(131071, 16)]
[InlineData(131073, 17)]
[InlineData(262143, 17)]
[InlineData(262145, 18)]
[InlineData(524287, 18)]
[InlineData(524289, 19)]
[InlineData(1048575, 19)]
[InlineData(1048577, 20)]
[InlineData(2097151, 20)]
[InlineData(2097153, 21)]
[InlineData(4194303, 21)]
[InlineData(4194305, 22)]
[InlineData(8388607, 22)]
[InlineData(8388609, 23)]
[InlineData(16777215, 23)]
[InlineData(16777217, 24)]
[InlineData(33554431, 24)]
[InlineData(33554433, 25)]
[InlineData(67108863, 25)]
[InlineData(67108865, 26)]
[InlineData(134217727, 26)]
[InlineData(134217729, 27)]
[InlineData(268435455, 27)]
[InlineData(268435457, 28)]
[InlineData(536870911, 28)]
[InlineData(536870913, 29)]
[InlineData(1073741823, 29)]
[InlineData(1073741825, 30)]
[InlineData(2147483647, 30)]
void TestValuesBetweenPowersReturnFloorExponent(int input, int expected)
{
    var actual = Method_id_375.CalcBase2LogFloor(input);
    Assert.Equal(expected, actual);
}
[Theory]
[InlineData(-1, 31)]
[InlineData(-2, 31)]
[InlineData(-3, 31)]
[InlineData(-2147483647, 31)]
[InlineData(int.MinValue, 31)]
void TestNegativeInputsReturnThirtyOne(int input, int expected)
{
    var actual = Method_id_375.CalcBase2LogFloor(input);
    Assert.Equal(expected, actual);
}

    }
}
