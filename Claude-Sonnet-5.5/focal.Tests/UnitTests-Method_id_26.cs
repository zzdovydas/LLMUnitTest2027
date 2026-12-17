using Xunit;

namespace focal.Tests
{
    public class Method_id_26Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUnsortedArrayIsSorted() { int[] input = new int[] { 5, 3, 1, 4, 2 }; Method_id_26.Sort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, input); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] input = new int[] { 1, 2, 3, 4, 5 }; Method_id_26.Sort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, input); }
[Fact] public void TestEmptyArrayRemainsEmpty() { int[] input = new int[0]; Method_id_26.Sort(input); Assert.Empty(input); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] input = new int[] { 7 }; Method_id_26.Sort(input); Assert.Equal(new int[] { 7 }, input); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] input = new int[] { 9, 7, 5, 3, 1 }; Method_id_26.Sort(input); Assert.Equal(new int[] { 1, 3, 5, 7, 9 }, input); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] input = new int[] { 3, 1, 2, 3, 1, 2 }; Method_id_26.Sort(input); Assert.Equal(new int[] { 1, 1, 2, 2, 3, 3 }, input); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { int[] input = new int[] { 0, -5, 3, -10, 8 }; Method_id_26.Sort(input); Assert.Equal(new int[] { -10, -5, 0, 3, 8 }, input); }
[Fact] public void TestArrayWithAllEqualElementsRemainsUnchanged() { int[] input = new int[] { 2, 2, 2, 2 }; Method_id_26.Sort(input); Assert.Equal(new int[] { 2, 2, 2, 2 }, input); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_26.Sort(null)); }

    }
}
