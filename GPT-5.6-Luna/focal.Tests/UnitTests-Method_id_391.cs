using Xunit;

namespace focal.Tests
{
    public class Method_id_391Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyArrayReturnsSameArray() { int[] array = new int[0]; int[] result = Method_id_391.bubbleSort(array); Assert.Same(array, result); Assert.Empty(result); }
[Fact] void TestSingleElementArrayRemainsUnchanged() { int[] array = new int[] { 42 }; int[] result = Method_id_391.bubbleSort(array); Assert.Same(array, result); Assert.Equal(new int[] { 42 }, result); }
[Fact] void TestSortedArrayRemainsSorted() { int[] array = new int[] { -5, 0, 2, 2, 9 }; int[] result = Method_id_391.bubbleSort(array); Assert.Same(array, result); Assert.Equal(new int[] { -5, 0, 2, 2, 9 }, result); }
[Fact] void TestUnsortedArrayIsSortedInPlace() { int[] array = new int[] { 5, 4, 3, 2, 1 }; int[] result = Method_id_391.bubbleSort(array); Assert.Same(array, result); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] void TestArrayWithDuplicatesNegativeValuesAndZerosIsSorted() { int[] array = new int[] { 3, -1, 3, 0, -1, 2 }; int[] result = Method_id_391.bubbleSort(array); Assert.Same(array, result); Assert.Equal(new int[] { -1, -1, 0, 2, 3, 3 }, result); }
[Fact] void TestNullArrayThrowsNullReferenceException() { int[] array = null; Assert.Throws<NullReferenceException>(() => Method_id_391.bubbleSort(array)); }

    }
}
