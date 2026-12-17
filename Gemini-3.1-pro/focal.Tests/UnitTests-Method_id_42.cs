using Xunit;

namespace focal.Tests
{
    public class Method_id_42Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { int[] input = null; Assert.Throws<NullReferenceException>(() => Method_id_42.SelectionSort(input)); }
[Fact] public void TestEmptyArrayRemainsEmpty() { int[] input = new int[0]; Method_id_42.SelectionSort(input); Assert.Empty(input); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] input = new int[] { 1 }; Method_id_42.SelectionSort(input); Assert.Equal(new int[] { 1 }, input); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] input = new int[] { 1, 2, 3, 4 }; Method_id_42.SelectionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4 }, input); }
[Fact] public void TestUnsortedArraySortsCorrectly() { int[] input = new int[] { 3, 2, 4, 5 }; Method_id_42.SelectionSort(input); Assert.Equal(new int[] { 2, 3, 4, 5 }, input); }
[Fact] public void TestReverseSortedArraySortsCorrectly() { int[] input = new int[] { 4, 3, 2, 5 }; Method_id_42.SelectionSort(input); Assert.Equal(new int[] { 2, 3, 4, 5 }, input); }

    }
}
