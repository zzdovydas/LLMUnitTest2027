using Xunit;

namespace focal.Tests
{
    public class Method_id_424Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullArrayThrowsNullReferenceException() { int[] arr = null; Assert.Throws<NullReferenceException>(() => Method_id_424.Sort(arr)); }
[Fact] public void TestEmptyArrayRemainsEmpty() { int[] arr = new int[0]; Method_id_424.Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] arr = new int[] { 5 }; Method_id_424.Sort(arr); Assert.Single(arr); Assert.Equal(5, arr[0]); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_424.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestReverseSortedArrayIsSortedCorrectly() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_424.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithDuplicatesIsSortedCorrectly() { int[] arr = new int[] { 4, 2, 2, 8, 3, 3, 1 }; int[] expected = new int[] { 1, 2, 2, 3, 3, 4, 8 }; Method_id_424.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithNegativeNumbersIsSortedCorrectly() { int[] arr = new int[] { -3, 5, -1, 0, -5 }; int[] expected = new int[] { -5, -3, -1, 0, 5 }; Method_id_424.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestLargeArrayWithMultipleGapsIsSortedCorrectly() { int[] arr = new int[] { 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 }; Method_id_424.Sort(arr); Assert.Equal(expected, arr); }

    }
}
