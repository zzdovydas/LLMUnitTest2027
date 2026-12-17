using Xunit;

namespace focal.Tests
{
    public class Method_id_392Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullArrayThrowsNullReferenceException() { var input = (int[])null; Assert.Throws<System.NullReferenceException>(() => Method_id_392.insertionSort(input)); }
[Fact] public void TestEmptyArrayReturnsSameEmptyArray() { var input = new int[0]; var result = Method_id_392.insertionSort(input); Assert.Same(input, result); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { var input = new[] { 42 }; var result = Method_id_392.insertionSort(input); Assert.Same(input, result); Assert.Equal(new[] { 42 }, result); }
[Fact] public void TestSortedArrayRemainsSorted() { var input = new[] { 1, 2, 3, 4, 5 }; var result = Method_id_392.insertionSort(input); Assert.Same(input, result); Assert.Equal(new[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestReverseSortedArrayIsSorted() { var input = new[] { 5, 4, 3, 2, 1 }; var result = Method_id_392.insertionSort(input); Assert.Same(input, result); Assert.Equal(new[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestUnsortedArrayWithDuplicatesAndNegativeValuesIsSorted() { var input = new[] { 3, -1, 2, 3, 0, -1 }; var result = Method_id_392.insertionSort(input); Assert.Same(input, result); Assert.Equal(new[] { -1, -1, 0, 2, 3, 3 }, result); }

    }
}
