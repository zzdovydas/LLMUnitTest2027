using Xunit;

namespace focal.Tests
{
    public class Method_id_491Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestAllWidthsLargeReturnsThree() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 2, new int[] { 3, 3, 3 }); Assert.Equal(3, result); }
[Fact] public void TestSmallestWidthInMiddleReturnsMinimum() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 3, new int[] { 3, 2, 1, 3 }); Assert.Equal(1, result); }
[Fact] public void TestEntryGreaterThanExitReturnsDefault() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(2, 1, new int[] { 1, 1, 1 }); Assert.Equal(3, result); }
[Fact] public void TestSingleElementRangeSmallerWidthReturnsWidth() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(1, 1, new int[] { 1, 2, 1 }); Assert.Equal(2, result); }
[Fact] public void TestRangeExcludesSmallerWidthOutsideRange() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(1, 2, new int[] { 1, 3, 3, 1 }); Assert.Equal(3, result); }
[Fact] public void TestDecreasingWidthsUpdatesTypeMultipleTimes() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 3, new int[] { 3, 2, 2, 1 }); Assert.Equal(1, result); }
[Fact] public void TestExitOutOfRangeThrowsIndexOutOfRangeException() { var instance = new Method_id_491(); Assert.Throws<IndexOutOfRangeException>(() => instance.TypeOfVehicle(0, 3, new int[] { 3, 3 })); }

    }
}
