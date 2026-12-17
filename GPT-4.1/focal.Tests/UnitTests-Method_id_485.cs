using Xunit;

namespace focal.Tests
{
    public class Method_id_485Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ReturnsTrueWhenThreeElementsInOrder() { var instance = new Method_id_485(); int[] array = {1, 2, 3}; bool result = instance.CheckThreeIndicesAligned(0, array); Assert.True(result); }
[Fact] public void ReturnsFalseWhenSecondElementGreaterThanThird() { var instance = new Method_id_485(); int[] array = {1, 3, 2}; bool result = instance.CheckThreeIndicesAligned(0, array); Assert.False(result); }
[Fact] public void ReturnsTrueWhenArrayShorterThanThreeElements() { var instance = new Method_id_485(); int[] array = {5}; bool result = instance.CheckThreeIndicesAligned(0, array); Assert.True(result); }
[Fact] public void ReturnsTrueWhenStartIndexAtEndOfArray() { var instance = new Method_id_485(); int[] array = {1, 2, 3, 4, 5}; bool result = instance.CheckThreeIndicesAligned(4, array); Assert.True(result); }
[Fact] public void ReturnsTrueForLastTwoElementsAscending() { var instance = new Method_id_485(); int[] array = {9, 8, 7, 2, 3}; bool result = instance.CheckThreeIndicesAligned(3, array); Assert.True(result); }
[Fact] public void ReturnsFalseForDescendingOrder() { var instance = new Method_id_485(); int[] array = {3, 2, 1}; bool result = instance.CheckThreeIndicesAligned(0, array); Assert.False(result); }
[Fact] public void ReturnsTrueWhenEqualElements() { var instance = new Method_id_485(); int[] array = {5, 5, 5}; bool result = instance.CheckThreeIndicesAligned(0, array); Assert.True(result); }
[Fact] public void ReturnsTrueWhenStartIndexEqualsArrayLengthMinusTwo() { var instance = new Method_id_485(); int[] array = {1, 2, 3, 4}; bool result = instance.CheckThreeIndicesAligned(2, array); Assert.True(result); }
[Fact] public void ThrowsArgumentOutOfRangeExceptionWhenStartIndexNegative() { var instance = new Method_id_485(); int[] array = {1, 2, 3}; Assert.Throws<IndexOutOfRangeException>(() => instance.CheckThreeIndicesAligned(-1, array)); }
[Fact] public void ThrowsArgumentOutOfRangeExceptionWhenStartIndexTooLarge() { var instance = new Method_id_485(); int[] array = {1, 2, 3}; Assert.Throws<IndexOutOfRangeException>(() => instance.CheckThreeIndicesAligned(5, array)); }

    }
}
