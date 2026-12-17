using Xunit;

namespace focal.Tests
{
    public class Method_id_375Tests
    {
        // Generated tests will be inserted below.
        [Fact]public void CalcBase2LogFloorZeroReturnsNegativeOne(){int x = 0;int expected = -1;int actual = Method_id_375.CalcBase2LogFloor(x);Assert.Equal(expected, actual);}
[Fact]public void CalcBase2LogFloorOneReturnsZero(){int x = 1;int expected = 0;int actual = Method_id_375.CalcBase2LogFloor(x);Assert.Equal(expected, actual);}
[Fact]public void CalcBase2LogFloorTwoReturnsOne(){int x = 2;int expected = 1;int actual = Method_id_375.CalcBase2LogFloor(x);Assert.Equal(expected, actual);}
[Fact]public void CalcBase2LogFloorThreeReturnsOne(){int x = 3;int expected = 1;int actual = Method_id_375.CalcBase2LogFloor(x);Assert.Equal(expected, actual);}
[Fact]public void CalcBase2LogFloorSevenReturnsTwo(){int x = 7;int expected = 2;int actual = Method_id_375.CalcBase2LogFloor(x);Assert.Equal(expected, actual);}
[Fact]public void CalcBase2LogFloorEightReturnsThree(){int x = 8;int expected = 3;int actual = Method_id_375.CalcBase2LogFloor(x);Assert.Equal(expected, actual);}
[Fact]public void CalcBase2LogFloorPowerOfTwoThirtyReturnsThirty(){int x = 1 << 30;int expected = 30;int actual = Method_id_375.CalcBase2LogFloor(x);Assert.Equal(expected, actual);}
[Fact]public void CalcBase2LogFloorIntMaxValueReturnsThirty(){int x = int.MaxValue;int expected = 30;int actual = Method_id_375.CalcBase2LogFloor(x);Assert.Equal(expected, actual);}
[Fact]public void CalcBase2LogFloorNegativeOneReturnsThirtyOne(){int x = -1;int expected = 31;int actual = Method_id_375.CalcBase2LogFloor(x);Assert.Equal(expected, actual);}
[Fact]public void CalcBase2LogFloorIntMinValueReturnsThirtyOne(){int x = int.MinValue;int expected = 31;int actual = Method_id_375.CalcBase2LogFloor(x);Assert.Equal(expected, actual);}
[Fact]public void CalcBase2LogFloorValueBeforePowerOfTwoReturnsExpected(){int x = 15;int expected = 3;int actual = Method_id_375.CalcBase2LogFloor(x);Assert.Equal(expected, actual);}
[Fact]public void CalcBase2LogFloorValueAfterPowerOfTwoReturnsExpected(){int x = 9;int expected = 3;int actual = Method_id_375.CalcBase2LogFloor(x);Assert.Equal(expected, actual);}

    }
}
