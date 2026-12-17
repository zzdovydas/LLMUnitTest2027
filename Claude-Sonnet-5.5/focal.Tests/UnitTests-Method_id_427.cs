using Xunit;

namespace focal.Tests
{
    public class Method_id_427Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsEmpty() { int[] arr = new int[0]; Method_id_427.Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSingleElementArrayUnchanged() { int[] arr = new int[] { 5 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 5 }, arr); }
[Fact] public void TestAlreadySortedArrayUnchanged() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void TestUnsortedArrayIsSorted() { int[] arr = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }, arr); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] arr = new int[] { 2, 2, 1, 1, 3, 3 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 1, 2, 2, 3, 3 }, arr); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { int[] arr = new int[] { 0, -3, 5, -1, 2 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { -3, -1, 0, 2, 5 }, arr); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_427.Sort(null)); }
[Fact] public void TestAllEqualElementsUnchanged() { int[] arr = new int[] { 7, 7, 7, 7 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 7, 7, 7, 7 }, arr); }

    }
}
