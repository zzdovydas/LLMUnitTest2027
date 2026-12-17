using Xunit;

namespace focal.Tests
{
    public class Method_id_424Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullArrayThrowsNullReferenceException() { int[] arr = null; Assert.Throws<NullReferenceException>(() => Method_id_424.Sort(arr)); }
[Fact] public void TestEmptyArrayStaysEmpty() { int[] arr = new int[0]; Method_id_424.Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSingleElementArrayStaysUnchanged() { int[] arr = {5}; Method_id_424.Sort(arr); Assert.Equal(new int[] {5}, arr); }
[Fact] public void TestAlreadySortedArrayStaysSorted() { int[] arr = {1, 2, 3, 4, 5}; int[] expected = {1, 2, 3, 4, 5}; Method_id_424.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestReverseSortedArrayGetsSorted() { int[] arr = {5, 4, 3, 2, 1}; int[] expected = {1, 2, 3, 4, 5}; Method_id_424.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestUnsortedArrayWithDistinctElementsGetsSorted() { int[] arr = {3, 1, 4, 2, 5}; int[] expected = {1, 2, 3, 4, 5}; Method_id_424.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestUnsortedArrayWithDuplicateElementsGetsSorted() { int[] arr = {3, 1, 4, 1, 5, 9, 2, 6, 5, 3}; int[] expected = {1, 1, 2, 3, 3, 4, 5, 5, 6, 9}; Method_id_424.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithNegativeNumbersGetsSorted() { int[] arr = {-5, -1, -10, 0, 2}; int[] expected = {-10, -5, -1, 0, 2}; Method_id_424.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithMixedNumbersGetsSorted() { int[] arr = {0, -3, 5, -1, 2, 0, 4, -2}; int[] expected = {-3, -2, -1, 0, 0, 2, 4, 5}; Method_id_424.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestLargerArrayGetsSorted() { int[] arr = {9, 8, 7, 6, 5, 4, 3, 2, 1, 0, 15, 12, 18, 11, 13, 10, 14, 17, 16, 19}; int[] expected = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19}; Method_id_424.Sort(arr); Assert.Equal(expected, arr); }

    }
}
