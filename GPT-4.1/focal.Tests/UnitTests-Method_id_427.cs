using Xunit;

namespace focal.Tests
{
    public class Method_id_427Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsUnchanged() { int[] arr = new int[0]; Method_id_427.Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] arr = new int[] { 42 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 42 }, arr); }
[Fact] public void TestAlreadySortedArrayRemainsSorted() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void TestReverseSortedArrayIsSortedAscending() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void TestArrayWithNegativeAndPositiveValuesIsSorted() { int[] arr = new int[] { 3, -1, 4, -5, 0 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { -5, -1, 0, 3, 4 }, arr); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] arr = new int[] { 2, 3, 2, 1, 3 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 2, 2, 3, 3 }, arr); }
[Fact] public void TestAllIdenticalElementsArrayRemainsUnchanged() { int[] arr = new int[] { 7, 7, 7, 7 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 7, 7, 7, 7 }, arr); }

    }
}
