using Xunit;

namespace focal.Tests
{
    public class Method_id_375Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(1, 0)] [InlineData(2, 1)] [InlineData(3, 1)] [InlineData(4, 2)] [InlineData(7, 2)] [InlineData(8, 3)] [InlineData(255, 7)] [InlineData(256, 8)] [InlineData(1024, 10)] [InlineData(65535, 15)] [InlineData(65536, 16)] public void TestCalcBase2LogFloorPositiveValues(int input, int expected) { int actual = Method_id_375.CalcBase2LogFloor(input); Assert.Equal(expected, actual); }
[Fact] public void TestCalcBase2LogFloorZeroReturnsMinusOne() { int input = 0; int actual = Method_id_375.CalcBase2LogFloor(input); Assert.Equal(-1, actual); }
[Fact] public void TestCalcBase2LogFloorMaxIntReturnsThirty() { int input = int.MaxValue; int actual = Method_id_375.CalcBase2LogFloor(input); Assert.Equal(30, actual); }
[Fact] public void TestCalcBase2LogFloorPowerOfTwoThirtyReturnsThirty() { int input = 1 << 30; int actual = Method_id_375.CalcBase2LogFloor(input); Assert.Equal(30, actual); }
[Fact] public void TestCalcBase2LogFloorMinusOneReturnsThirtyOne() { int input = -1; int actual = Method_id_375.CalcBase2LogFloor(input); Assert.Equal(31, actual); }
[Fact] public void TestCalcBase2LogFloorMinIntReturnsThirtyOne() { int input = int.MinValue; int actual = Method_id_375.CalcBase2LogFloor(input); Assert.Equal(31, actual); }

    }
}
