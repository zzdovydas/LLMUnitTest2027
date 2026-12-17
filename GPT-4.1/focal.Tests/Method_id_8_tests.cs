using Xunit;

namespace focal.Tests
{
    public class Method_id_8Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayUnchanged() { int[] arr = new int[0]; Method_id_8.Selection_Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSingleElementArrayUnchanged() { int[] arr = new int[] { 42 }; int[] expected = new int[] { 42 }; Method_id_8.Selection_Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestAlreadySortedArrayUnchanged() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_8.Selection_Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_8.Selection_Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithDuplicates() { int[] arr = new int[] { 4, 2, 5, 2, 3 }; int[] expected = new int[] { 2, 2, 3, 4, 5 }; Method_id_8.Selection_Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestAllElementsEqual() { int[] arr = new int[] { 7, 7, 7, 7 }; int[] expected = new int[] { 7, 7, 7, 7 }; Method_id_8.Selection_Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithNegativeNumbers() { int[] arr = new int[] { -2, 4, 1, -5, 0 }; int[] expected = new int[] { -5, -2, 0, 1, 4 }; Method_id_8.Selection_Sort(arr); Assert.Equal(expected, arr); }

    }
}
