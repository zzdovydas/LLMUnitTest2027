using Xunit;

namespace focal.Tests
{
    public class Method_id_375Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCalcBase2LogFloorInputOneReturnsZero() { int input = 1; int expected = 0; int result = Method_id_375.CalcBase2LogFloor(input); Assert.Equal(expected, result); }
[Fact] public void TestCalcBase2LogFloorInputZeroReturnsNegativeOne() { int input = 0; int expected = -1; int result = Method_id_375.CalcBase2LogFloor(input); Assert.Equal(expected, result); }
[Fact] public void TestCalcBase2LogFloorPowerOfTwo() { int input = 8; int expected = 3; int result = Method_id_375.CalcBase2LogFloor(input); Assert.Equal(expected, result); }
[Fact] public void TestCalcBase2LogFloorMaxIntValue() { int input = int.MaxValue; int expected = 30; int result = Method_id_375.CalcBase2LogFloor(input); Assert.Equal(expected, result); }
[Fact] public void TestCalcBase2LogFloorNonPowerOfTwo() { int input = 18; int expected = 4; int result = Method_id_375.CalcBase2LogFloor(input); Assert.Equal(expected, result); }

    }
}
