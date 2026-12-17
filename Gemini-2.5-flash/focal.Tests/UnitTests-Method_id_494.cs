using Xunit;

namespace focal.Tests
{
    public class Method_id_494Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ReverseMiddleSegment() { Method_id_494 instance = new Method_id_494(); int[] array = {1, 2, 3, 4, 5}; int beginning = 1; int ending = 3; int[] expected = {1, 4, 3, 2, 5}; instance.Reverse(array, beginning, ending); Assert.Equal(expected, array); }
[Fact] public void ReverseFullArray() { Method_id_494 instance = new Method_id_494(); int[] array = {1, 2, 3, 4, 5}; int beginning = 0; int ending = 4; int[] expected = {5, 4, 3, 2, 1}; instance.Reverse(array, beginning, ending); Assert.Equal(expected, array); }
[Fact] public void ReverseSingleElement() { Method_id_494 instance = new Method_id_494(); int[] array = {1, 2, 3, 4, 5}; int beginning = 2; int ending = 2; int[] expected = {1, 2, 3, 4, 5}; instance.Reverse(array, beginning, ending); Assert.Equal(expected, array); }
[Fact] public void ReverseEmptySegmentBeginningGreaterThanEnding() { Method_id_494 instance = new Method_id_494(); int[] array = {1, 2, 3, 4, 5}; int beginning = 3; int ending = 1; int[] expected = {1, 2, 3, 4, 5}; instance.Reverse(array, beginning, ending); Assert.Equal(expected, array); }
[Fact] public void NullArrayThrowsNullReferenceException() { Method_id_494 instance = new Method_id_494(); int[] array = null; int beginning = 0; int ending = 0; Assert.Throws<NullReferenceException>(() => instance.Reverse(array, beginning, ending)); }
[Fact] public void BeginningIndexOutOfBoundsThrowsIndexOutOfRangeException() { Method_id_494 instance = new Method_id_494(); int[] array = {1, 2, 3}; int beginning = -1; int ending = 1; Assert.Throws<IndexOutOfRangeException>(() => instance.Reverse(array, beginning, ending)); }
[Fact] public void EndingIndexOutOfBoundsThrowsIndexOutOfRangeException() { Method_id_494 instance = new Method_id_494(); int[] array = {1, 2, 3}; int beginning = 0; int ending = 3; Assert.Throws<IndexOutOfRangeException>(() => instance.Reverse(array, beginning, ending)); }
[Fact] public void EmptyArrayThrowsIndexOutOfRangeException() { Method_id_494 instance = new Method_id_494(); int[] array = new int[0]; int beginning = 0; int ending = 0; Assert.Throws<IndexOutOfRangeException>(() => instance.Reverse(array, beginning, ending)); }
[Fact] public void ReverseArrayWithNegativeNumbers() { Method_id_494 instance = new Method_id_494(); int[] array = {-1, -2, -3, -4, -5}; int beginning = 1; int ending = 3; int[] expected = {-1, -4, -3, -2, -5}; instance.Reverse(array, beginning, ending); Assert.Equal(expected, array); }
[Fact] public void ReverseArrayWithDuplicates() { Method_id_494 instance = new Method_id_494(); int[] array = {1, 2, 2, 3, 1}; int beginning = 0; int ending = 4; int[] expected = {1, 3, 2, 2, 1}; instance.Reverse(array, beginning, ending); Assert.Equal(expected, array); }

    }
}
