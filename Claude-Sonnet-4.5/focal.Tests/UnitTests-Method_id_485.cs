using Xunit;

namespace focal.Tests
{
    public class Method_id_485Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestThreeElementsAscendingReturnsTrue() { var instance = new Method_id_485(); int[] array = new int[] { 1, 2, 3 }; bool result = instance.CheckThreeIndicesAligned(0, array); Assert.True(result); }
[Fact] internal void TestThreeElementsDescendingReturnsFalse() { var instance = new Method_id_485(); int[] array = new int[] { 3, 2, 1 }; bool result = instance.CheckThreeIndicesAligned(0, array); Assert.False(result); }
[Fact] internal void TestFirstElementGreaterThanSecondReturnsFalse() { var instance = new Method_id_485(); int[] array = new int[] { 5, 2, 3 }; bool result = instance.CheckThreeIndicesAligned(0, array); Assert.False(result); }
[Fact] internal void TestSecondElementGreaterThanThirdReturnsFalse() { var instance = new Method_id_485(); int[] array = new int[] { 1, 5, 3 }; bool result = instance.CheckThreeIndicesAligned(0, array); Assert.False(result); }
[Fact] internal void TestEqualElementsReturnsTrue() { var instance = new Method_id_485(); int[] array = new int[] { 2, 2, 2 }; bool result = instance.CheckThreeIndicesAligned(0, array); Assert.True(result); }
[Fact] internal void TestStartIndexAtEndMinusOneReturnsTrue() { var instance = new Method_id_485(); int[] array = new int[] { 1, 2, 3, 4 }; bool result = instance.CheckThreeIndicesAligned(2, array); Assert.True(result); }
[Fact] internal void TestStartIndexAtEndMinusOneFalseCase() { var instance = new Method_id_485(); int[] array = new int[] { 1, 2, 5, 4 }; bool result = instance.CheckThreeIndicesAligned(2, array); Assert.False(result); }
[Fact] internal void TestStartIndexAtLastElementReturnsTrue() { var instance = new Method_id_485(); int[] array = new int[] { 1, 2, 3 }; bool result = instance.CheckThreeIndicesAligned(2, array); Assert.True(result); }
[Fact] internal void TestTwoElementsAscendingReturnsTrue() { var instance = new Method_id_485(); int[] array = new int[] { 1, 2 }; bool result = instance.CheckThreeIndicesAligned(0, array); Assert.True(result); }
[Fact] internal void TestTwoElementsDescendingReturnsFalse() { var instance = new Method_id_485(); int[] array = new int[] { 2, 1 }; bool result = instance.CheckThreeIndicesAligned(0, array); Assert.False(result); }
[Fact] internal void TestSingleElementReturnsTrue() { var instance = new Method_id_485(); int[] array = new int[] { 5 }; bool result = instance.CheckThreeIndicesAligned(0, array); Assert.True(result); }
[Fact] internal void TestMiddleIndexWithAscendingReturnsTrue() { var instance = new Method_id_485(); int[] array = new int[] { 5, 1, 2, 3, 10 }; bool result = instance.CheckThreeIndicesAligned(1, array); Assert.True(result); }
[Fact] internal void TestMiddleIndexWithDescendingReturnsFalse() { var instance = new Method_id_485(); int[] array = new int[] { 5, 3, 2, 1, 10 }; bool result = instance.CheckThreeIndicesAligned(1, array); Assert.False(result); }
[Fact] internal void TestLargeArrayAscendingReturnsTrue() { var instance = new Method_id_485(); int[] array = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }; bool result = instance.CheckThreeIndicesAligned(0, array); Assert.True(result); }
[Fact] internal void TestNegativeNumbersAscendingReturnsTrue() { var instance = new Method_id_485(); int[] array = new int[] { -3, -2, -1 }; bool result = instance.CheckThreeIndicesAligned(0, array); Assert.True(result); }
[Fact] internal void TestMixedPositiveNegativeAscendingReturnsTrue() { var instance = new Method_id_485(); int[] array = new int[] { -1, 0, 1 }; bool result = instance.CheckThreeIndicesAligned(0, array); Assert.True(result); }

    }
}
