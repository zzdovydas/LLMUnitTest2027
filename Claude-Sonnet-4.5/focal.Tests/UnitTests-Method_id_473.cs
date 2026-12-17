using Xunit;

namespace focal.Tests
{
    public class Method_id_473Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestArrayWithNonZeroElementReturnsTrue() { var instance = new Method_id_473(); int[] array = new int[] { 1, 2, 3 }; bool result = instance.ContainsALadders(array); Assert.True(result); }
[Fact] internal void TestArrayWithAllZerosReturnsFalse() { var instance = new Method_id_473(); int[] array = new int[] { 0, 0, 0 }; bool result = instance.ContainsALadders(array); Assert.False(result); }
[Fact] internal void TestEmptyArrayReturnsFalse() { var instance = new Method_id_473(); int[] array = new int[] { }; bool result = instance.ContainsALadders(array); Assert.False(result); }
[Fact] internal void TestArrayWithSingleNonZeroElementReturnsTrue() { var instance = new Method_id_473(); int[] array = new int[] { 5 }; bool result = instance.ContainsALadders(array); Assert.True(result); }
[Fact] internal void TestArrayWithSingleZeroElementReturnsFalse() { var instance = new Method_id_473(); int[] array = new int[] { 0 }; bool result = instance.ContainsALadders(array); Assert.False(result); }
[Fact] internal void TestArrayWithNonZeroElementAtBeginningReturnsTrue() { var instance = new Method_id_473(); int[] array = new int[] { 1, 0, 0 }; bool result = instance.ContainsALadders(array); Assert.True(result); }
[Fact] internal void TestArrayWithNonZeroElementAtEndReturnsTrue() { var instance = new Method_id_473(); int[] array = new int[] { 0, 0, 1 }; bool result = instance.ContainsALadders(array); Assert.True(result); }
[Fact] internal void TestArrayWithNonZeroElementInMiddleReturnsTrue() { var instance = new Method_id_473(); int[] array = new int[] { 0, 1, 0 }; bool result = instance.ContainsALadders(array); Assert.True(result); }
[Fact] internal void TestArrayWithNegativeNonZeroElementReturnsTrue() { var instance = new Method_id_473(); int[] array = new int[] { -1, 0, 0 }; bool result = instance.ContainsALadders(array); Assert.True(result); }

    }
}
