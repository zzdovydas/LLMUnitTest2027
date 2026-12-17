using Xunit;

namespace focal.Tests
{
    public class Method_id_428Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullArrayThrowsNullReferenceException() { int[] arr = null; Assert.Throws<NullReferenceException>(() => Method_id_428.Sort(arr)); }
[Fact] public void TestEmptyArraySortsCorrectly() { int[] arr = new int[0]; Method_id_428.Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSingleElementArraySortsCorrectly() { int[] arr = {5}; Method_id_428.Sort(arr); Assert.Single(arr, 5); }
[Fact] public void TestTwoElementUnsortedArraySortsCorrectly() { int[] arr = {2, 1}; int[] expected = {1, 2}; Method_id_428.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestSortedArrayStaysSorted() { int[] arr = {1, 2, 3, 4, 5}; int[] expected = {1, 2, 3, 4, 5}; Method_id_428.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestReverseSortedArraySortsCorrectly() { int[] arr = {5, 4, 3, 2, 1}; int[] expected = {1, 2, 3, 4, 5}; Method_id_428.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithDuplicatesSortsCorrectly() { int[] arr = {3, 1, 4, 1, 5, 9, 2, 6}; int[] expected = {1, 1, 2, 3, 4, 5, 6, 9}; Method_id_428.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithNegativeNumbersSortsCorrectly() { int[] arr = {-5, -1, -3, -2}; int[] expected = {-5, -3, -2, -1}; Method_id_428.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithMixedNumbersSortsCorrectly() { int[] arr = {0, -2, 5, -1, 3}; int[] expected = {-2, -1, 0, 3, 5}; Method_id_428.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestLargerUnsortedArraySortsCorrectly() { int[] arr = {9, 2, 7, 4, 8, 3, 1, 6, 5}; int[] expected = {1, 2, 3, 4, 5, 6, 7, 8, 9}; Method_id_428.Sort(arr); Assert.Equal(expected, arr); }

    }
}
