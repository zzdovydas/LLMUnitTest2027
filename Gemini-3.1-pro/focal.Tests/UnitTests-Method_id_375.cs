using Xunit;

namespace focal.Tests
{
    public class Method_id_375Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(1, 0)] [InlineData(2, 1)] [InlineData(3, 1)] [InlineData(1024, 10)] [InlineData(2147483647, 30)] public void TestCalcBase2LogFloorWithPositiveNumbersReturnsCorrectLogFloor(int input, int expected) { int result = Method_id_375.CalcBase2LogFloor(input); Assert.Equal(expected, result); }
[Fact] public void TestCalcBase2LogFloorWithZeroReturnsMinusOne() { int input = 0; int expected = -1; int result = Method_id_375.CalcBase2LogFloor(input); Assert.Equal(expected, result); }
[Fact] public void TestCalcBase2LogFloorWithNegativeNumberReturnsThirtyOne() { int input = -1; int expected = 31; int result = Method_id_375.CalcBase2LogFloor(input); Assert.Equal(expected, result); }
[Fact] public void TestCalcBase2LogFloorWithPowerOfTwoReturnsExactLog() { int input = 65536; int expected = 16; int result = Method_id_375.CalcBase2LogFloor(input); Assert.Equal(expected, result); }
[Fact] public void TestCalcBase2LogFloorWithOneLessThanPowerOfTwoReturnsFloor() { int input = 65535; int expected = 15; int result = Method_id_375.CalcBase2LogFloor(input); Assert.Equal(expected, result); }

    }
}
