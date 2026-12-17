using Xunit;

namespace focal.Tests
{
    public class Method_id_427Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SortEmptyArrayDoesNothing() { int[] arr = new int[0]; Method_id_427.Sort(arr); Assert.Empty(arr); }
[Fact] public void SortSingleElementArrayRemainsUnchanged() { int[] arr = new int[] { 5 }; Method_id_427.Sort(arr); Assert.Single(arr); Assert.Equal(5, arr[0]); }
[Fact] public void SortAlreadySortedArrayRemainsUnchanged() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void SortReverseSortedArraySortsAscending() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void SortArrayWithDuplicatesSortsCorrectly() { int[] arr = new int[] { 3, 1, 2, 3, 1 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, arr); }
[Fact] public void SortNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_427.Sort(null)); }
[Fact] public void SortArrayWithNegativeNumbersSortsCorrectly() { int[] arr = new int[] { -1, -5, 3, 0, 2 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, arr); }

    }
}
