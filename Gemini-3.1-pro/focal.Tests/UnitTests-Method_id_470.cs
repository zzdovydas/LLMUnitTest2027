using Xunit;

namespace focal.Tests
{
    public class Method_id_470Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUnsortedArrayPartitionsCorrectly() { int[] array = new int[] { 9, 2, 7, 4, 5, 8, 1, 3, 6 }; int result = Method_id_470.partition(array, 0, array.Length - 1); Assert.Equal(5, result); }
[Fact] public void TestSortedArrayPartitionsCorrectly() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_470.partition(array, 0, array.Length - 1); Assert.Equal(3, result); }
[Fact] public void TestReverseSortedArrayPartitionsCorrectly() { int[] array = new int[] { 5, 4, 3, 2, 1 }; int result = Method_id_470.partition(array, 0, array.Length - 1); Assert.Equal(3, result); }
[Fact] public void TestArrayWithSameElementsPartitionsCorrectly() { int[] array = new int[] { 2, 2, 2, 2 }; int result = Method_id_470.partition(array, 0, array.Length - 1); Assert.Equal(2, result); }
[Fact] public void TestSubRangePartitionsCorrectly() { int[] array = new int[] { 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 }; int result = Method_id_470.partition(array, 3, 6); Assert.Equal(5, result); }
[Fact] public void TestTwoElementsPartitionsCorrectly() { int[] array = new int[] { 2, 1 }; int result = Method_id_470.partition(array, 0, 1); Assert.Equal(1, result); }
[Fact] public void TestTwoElementsSortedPartitionsCorrectly() { int[] array = new int[] { 1, 2 }; int result = Method_id_470.partition(array, 0, 1); Assert.Equal(1, result); }

    }
}
