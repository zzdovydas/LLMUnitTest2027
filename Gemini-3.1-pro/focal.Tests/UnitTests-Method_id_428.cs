using Xunit;

namespace focal.Tests
{
    public class Method_id_428Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortNullArrayThrowsNullReferenceException() { int[] arr = null; Assert.Throws<NullReferenceException>(() => Method_id_428.Sort(arr)); }
[Fact] public void TestSortEmptyArrayDoesNothing() { int[] arr = new int[0]; Method_id_428.Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSortSingleElementArrayDoesNothing() { int[] arr = new int[] { 42 }; Method_id_428.Sort(arr); Assert.Single(arr); Assert.Equal(42, arr[0]); }
[Fact] public void TestSortAlreadySortedArrayRemainsSorted() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_428.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestSortReverseSortedArrayBecomesSorted() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_428.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestSortArrayWithDuplicatesBecomesSorted() { int[] arr = new int[] { 3, 1, 2, 3, 1 }; int[] expected = new int[] { 1, 1, 2, 3, 3 }; Method_id_428.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestSortArrayWithNegativeNumbersBecomesSorted() { int[] arr = new int[] { -1, -5, 3, 0, 2 }; int[] expected = new int[] { -5, -1, 0, 2, 3 }; Method_id_428.Sort(arr); Assert.Equal(expected, arr); }

    }
}
