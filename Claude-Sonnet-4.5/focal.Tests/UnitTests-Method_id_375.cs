using Xunit;

namespace focal.Tests
{
    public class Method_id_375Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCalcBase2LogFloorWithPowerOfTwo() { int result = Method_id_375.CalcBase2LogFloor(8); Assert.Equal(3, result); }
[Fact] public void TestCalcBase2LogFloorWithOne() { int result = Method_id_375.CalcBase2LogFloor(1); Assert.Equal(0, result); }
[Fact] public void TestCalcBase2LogFloorWithTwo() { int result = Method_id_375.CalcBase2LogFloor(2); Assert.Equal(1, result); }
[Fact] public void TestCalcBase2LogFloorWithFour() { int result = Method_id_375.CalcBase2LogFloor(4); Assert.Equal(2, result); }
[Fact] public void TestCalcBase2LogFloorWithSixteen() { int result = Method_id_375.CalcBase2LogFloor(16); Assert.Equal(4, result); }
[Fact] public void TestCalcBase2LogFloorWithNonPowerOfTwo() { int result = Method_id_375.CalcBase2LogFloor(7); Assert.Equal(2, result); }
[Fact] public void TestCalcBase2LogFloorWithThree() { int result = Method_id_375.CalcBase2LogFloor(3); Assert.Equal(1, result); }
[Fact] public void TestCalcBase2LogFloorWithFive() { int result = Method_id_375.CalcBase2LogFloor(5); Assert.Equal(2, result); }
[Fact] public void TestCalcBase2LogFloorWithFifteen() { int result = Method_id_375.CalcBase2LogFloor(15); Assert.Equal(3, result); }
[Fact] public void TestCalcBase2LogFloorWithThirtyOne() { int result = Method_id_375.CalcBase2LogFloor(31); Assert.Equal(4, result); }
[Fact] public void TestCalcBase2LogFloorWithSixtyThree() { int result = Method_id_375.CalcBase2LogFloor(63); Assert.Equal(5, result); }
[Fact] public void TestCalcBase2LogFloorWithMaxInt() { int result = Method_id_375.CalcBase2LogFloor(int.MaxValue); Assert.Equal(30, result); }
[Fact] public void TestCalcBase2LogFloorWithLargeNumber() { int result = Method_id_375.CalcBase2LogFloor(1024); Assert.Equal(10, result); }
[Fact] public void TestCalcBase2LogFloorWithOneThousand() { int result = Method_id_375.CalcBase2LogFloor(1000); Assert.Equal(9, result); }
[Fact] public void TestCalcBase2LogFloorWithOneTwentyEight() { int result = Method_id_375.CalcBase2LogFloor(128); Assert.Equal(7, result); }
[Fact] public void TestCalcBase2LogFloorWithOneTwentySeven() { int result = Method_id_375.CalcBase2LogFloor(127); Assert.Equal(6, result); }
[Fact] public void TestCalcBase2LogFloorWithSixtyFour() { int result = Method_id_375.CalcBase2LogFloor(64); Assert.Equal(6, result); }
[Fact] public void TestCalcBase2LogFloorWithThirtyTwo() { int result = Method_id_375.CalcBase2LogFloor(32); Assert.Equal(5, result); }
[Fact] public void TestCalcBase2LogFloorWithTwoFiftyFive() { int result = Method_id_375.CalcBase2LogFloor(255); Assert.Equal(7, result); }
[Fact] public void TestCalcBase2LogFloorWithTwoFiftySix() { int result = Method_id_375.CalcBase2LogFloor(256); Assert.Equal(8, result); }

    }
}
