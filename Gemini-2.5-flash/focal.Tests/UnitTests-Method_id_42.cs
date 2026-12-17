using Xunit;

namespace focal.Tests
{
    public class Method_id_42Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullArrayThrowsNullReferenceException() { int[] arr = null; Assert.Throws<NullReferenceException>(() => Method_id_42.SelectionSort(arr)); }
[Fact] public void TestEmptyArrayDoesNothing() { int[] arr = new int[0]; int[] expected = new int[0]; Method_id_42.SelectionSort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestSingleElementArrayDoesNothing() { int[] arr = new int[] { 5 }; int[] expected = new int[] { 5 }; Method_id_42.SelectionSort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestTwoElementsArrayIncorrectlySorted() { int[] arr = new int[] { 5, 1 }; int[] expected = new int[] { 5, 1 }; Method_id_42.SelectionSort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestThreeElementsArrayPartiallySorted() { int[] arr = new int[] { 3, 1, 2 }; int[] expected = new int[] { 1, 3, 2 }; Method_id_42.SelectionSort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayAlreadySortedNoChanges() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_42.SelectionSort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithDuplicatesPartialSort() { int[] arr = new int[] { 5, 1, 5, 2 }; int[] expected = new int[] { 1, 5, 5, 2 }; Method_id_42.SelectionSort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithNegativeNumbersPartialSort() { int[] arr = new int[] { -3, -1, -5 }; int[] expected = new int[] { -3, -1, -5 }; Method_id_42.SelectionSort(arr); Assert.Equal(expected, arr); }

    }
}
