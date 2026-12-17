using Xunit;

namespace focal.Tests
{
    public class Method_id_494Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestReverseSubArrayReturnsReversedSubArray() { Method_id_494 instance = new Method_id_494(); int[] array = new int[] { 1, 2, 3, 4, 5 }; instance.Reverse(array, 1, 3); Assert.Equal(new int[] { 1, 4, 3, 2, 5 }, array); }
[Fact] public void TestReverseEntireArrayReturnsReversedArray() { Method_id_494 instance = new Method_id_494(); int[] array = new int[] { 1, 2, 3, 4 }; instance.Reverse(array, 0, 3); Assert.Equal(new int[] { 4, 3, 2, 1 }, array); }
[Fact] public void TestReverseSingleElementReturnsUnchangedArray() { Method_id_494 instance = new Method_id_494(); int[] array = new int[] { 1, 2, 3 }; instance.Reverse(array, 1, 1); Assert.Equal(new int[] { 1, 2, 3 }, array); }
[Fact] public void TestReverseWithBeginningGreaterThanEndingReturnsUnchangedArray() { Method_id_494 instance = new Method_id_494(); int[] array = new int[] { 1, 2, 3 }; instance.Reverse(array, 2, 1); Assert.Equal(new int[] { 1, 2, 3 }, array); }
[Fact] public void TestReverseOutOfRangeThrowsIndexOutOfRangeException() { Method_id_494 instance = new Method_id_494(); int[] array = new int[] { 1, 2, 3 }; Assert.Throws<IndexOutOfRangeException>(() => instance.Reverse(array, -1, 1)); }
[Fact] public void TestReverseNullArrayThrowsNullReferenceException() { Method_id_494 instance = new Method_id_494(); int[] array = null; Assert.Throws<NullReferenceException>(() => instance.Reverse(array, 0, 1)); }

    }
}
