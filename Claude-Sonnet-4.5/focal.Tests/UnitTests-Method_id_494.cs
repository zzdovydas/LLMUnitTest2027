using Xunit;

namespace focal.Tests
{
    public class Method_id_494Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestReverseWithSingleElement() { Method_id_494 instance = new Method_id_494(); int[] array = new int[] { 5 }; instance.Reverse(array, 0, 0); Assert.Equal(new int[] { 5 }, array); }
[Fact] internal void TestReverseWithTwoElements() { Method_id_494 instance = new Method_id_494(); int[] array = new int[] { 1, 2 }; instance.Reverse(array, 0, 1); Assert.Equal(new int[] { 2, 1 }, array); }
[Fact] internal void TestReverseWithMultipleElements() { Method_id_494 instance = new Method_id_494(); int[] array = new int[] { 1, 2, 3, 4, 5 }; instance.Reverse(array, 0, 4); Assert.Equal(new int[] { 5, 4, 3, 2, 1 }, array); }
[Fact] internal void TestReversePartialArray() { Method_id_494 instance = new Method_id_494(); int[] array = new int[] { 1, 2, 3, 4, 5 }; instance.Reverse(array, 1, 3); Assert.Equal(new int[] { 1, 4, 3, 2, 5 }, array); }
[Fact] internal void TestReverseMiddleSection() { Method_id_494 instance = new Method_id_494(); int[] array = new int[] { 10, 20, 30, 40, 50, 60 }; instance.Reverse(array, 2, 4); Assert.Equal(new int[] { 10, 20, 50, 40, 30, 60 }, array); }
[Fact] internal void TestReverseBeginningEqualsEnding() { Method_id_494 instance = new Method_id_494(); int[] array = new int[] { 7, 8, 9 }; instance.Reverse(array, 1, 1); Assert.Equal(new int[] { 7, 8, 9 }, array); }
[Fact] internal void TestReverseEntireArray() { Method_id_494 instance = new Method_id_494(); int[] array = new int[] { 3, 6, 9, 12 }; instance.Reverse(array, 0, 3); Assert.Equal(new int[] { 12, 9, 6, 3 }, array); }
[Fact] internal void TestReverseWithNegativeNumbers() { Method_id_494 instance = new Method_id_494(); int[] array = new int[] { -1, -2, -3, -4 }; instance.Reverse(array, 0, 3); Assert.Equal(new int[] { -4, -3, -2, -1 }, array); }
[Fact] internal void TestReverseLastTwoElements() { Method_id_494 instance = new Method_id_494(); int[] array = new int[] { 1, 2, 3, 4, 5 }; instance.Reverse(array, 3, 4); Assert.Equal(new int[] { 1, 2, 3, 5, 4 }, array); }
[Fact] internal void TestReverseFirstTwoElements() { Method_id_494 instance = new Method_id_494(); int[] array = new int[] { 10, 20, 30, 40 }; instance.Reverse(array, 0, 1); Assert.Equal(new int[] { 20, 10, 30, 40 }, array); }

    }
}
