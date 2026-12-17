using Xunit;

namespace focal.Tests
{
    public class Method_id_494Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestReverseEntireArray() { var instance = new Method_id_494(); int[] array = new int[] { 1, 2, 3, 4, 5 }; instance.Reverse(array, 0, 4); Assert.Equal(new int[] { 5, 4, 3, 2, 1 }, array); }
[Fact] public void TestReversePartialRange() { var instance = new Method_id_494(); int[] array = new int[] { 1, 2, 3, 4, 5 }; instance.Reverse(array, 1, 3); Assert.Equal(new int[] { 1, 4, 3, 2, 5 }, array); }
[Fact] public void TestReverseSingleElementRange() { var instance = new Method_id_494(); int[] array = new int[] { 1, 2, 3 }; instance.Reverse(array, 1, 1); Assert.Equal(new int[] { 1, 2, 3 }, array); }
[Fact] public void TestReverseBeginningGreaterThanEndingNoChange() { var instance = new Method_id_494(); int[] array = new int[] { 1, 2, 3 }; instance.Reverse(array, 2, 1); Assert.Equal(new int[] { 1, 2, 3 }, array); }
[Fact] public void TestReverseEvenNumberOfElements() { var instance = new Method_id_494(); int[] array = new int[] { 1, 2, 3, 4 }; instance.Reverse(array, 0, 3); Assert.Equal(new int[] { 4, 3, 2, 1 }, array); }
[Fact] public void TestReverseEndingOutOfRangeThrowsException() { var instance = new Method_id_494(); int[] array = new int[] { 1, 2, 3 }; Assert.Throws<IndexOutOfRangeException>(() => instance.Reverse(array, 0, 3)); }
[Fact] public void TestReverseNegativeBeginningThrowsException() { var instance = new Method_id_494(); int[] array = new int[] { 1, 2, 3 }; Assert.Throws<IndexOutOfRangeException>(() => instance.Reverse(array, -1, 1)); }
[Fact] public void TestReverseNullArrayThrowsException() { var instance = new Method_id_494(); Assert.Throws<NullReferenceException>(() => instance.Reverse(null, 0, 1)); }

    }
}
