using Xunit;

namespace focal.Tests
{
    public class Method_id_491Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSingleSegmentWithWidth3Returns3() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 0, new int[] { 3 }); Assert.Equal(3, result); }
[Fact] internal void TestSingleSegmentWithWidth2Returns2() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 0, new int[] { 2 }); Assert.Equal(2, result); }
[Fact] internal void TestSingleSegmentWithWidth1Returns1() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 0, new int[] { 1 }); Assert.Equal(1, result); }
[Fact] internal void TestMultipleSegmentsAllWidth3Returns3() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 2, new int[] { 3, 3, 3 }); Assert.Equal(3, result); }
[Fact] internal void TestMultipleSegmentsWithNarrowestWidth1Returns1() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 2, new int[] { 3, 1, 3 }); Assert.Equal(1, result); }
[Fact] internal void TestMultipleSegmentsWithNarrowestWidth2Returns2() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 2, new int[] { 3, 2, 3 }); Assert.Equal(2, result); }
[Fact] internal void TestMultipleSegmentsDecreasingWidthReturnsMinimum() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 2, new int[] { 3, 2, 1 }); Assert.Equal(1, result); }
[Fact] internal void TestMultipleSegmentsIncreasingWidthReturnsMinimum() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 2, new int[] { 1, 2, 3 }); Assert.Equal(1, result); }
[Fact] internal void TestPartialRangeFromMiddleToEnd() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(1, 3, new int[] { 3, 2, 1, 2 }); Assert.Equal(1, result); }
[Fact] internal void TestPartialRangeFromStartToMiddle() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 1, new int[] { 2, 3, 1 }); Assert.Equal(2, result); }
[Fact] internal void TestPartialRangeInMiddleOfArray() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(2, 4, new int[] { 3, 3, 2, 1, 3, 3 }); Assert.Equal(1, result); }
[Fact] internal void TestLongRouteWithMultipleNarrowSegments() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 5, new int[] { 3, 2, 3, 1, 3, 2 }); Assert.Equal(1, result); }
[Fact] internal void TestEntryEqualsExitAtLastIndex() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(4, 4, new int[] { 3, 3, 3, 3, 1 }); Assert.Equal(1, result); }
[Fact] internal void TestAllSegmentsWidth2Returns2() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 3, new int[] { 2, 2, 2, 2 }); Assert.Equal(2, result); }
[Fact] internal void TestAllSegmentsWidth1Returns1() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 3, new int[] { 1, 1, 1, 1 }); Assert.Equal(1, result); }

    }
}
