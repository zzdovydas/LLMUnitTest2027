using Xunit;

namespace focal.Tests
{
    public class Method_id_40Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_40.InsertionSort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestReverseSortedArrayIsSortedCorrectly() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_40.InsertionSort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithDuplicatesIsSortedCorrectly() { int[] arr = new int[] { 3, 1, 2, 3, 1 }; int[] expected = new int[] { 1, 1, 2, 3, 3 }; Method_id_40.InsertionSort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] arr = new int[] { 42 }; int[] expected = new int[] { 42 }; Method_id_40.InsertionSort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestEmptyArrayRemainsUnchanged() { int[] arr = new int[0]; int[] expected = new int[0]; Method_id_40.InsertionSort(arr); Assert.Equal(expected, arr); }

    }
}
