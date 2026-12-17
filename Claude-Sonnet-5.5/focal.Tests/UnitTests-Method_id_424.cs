using Xunit;

namespace focal.Tests
{
    public class Method_id_424Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsEmpty() { int[] arr = new int[0]; Method_id_424.Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSingleElementArrayUnchanged() { int[] arr = new int[] { 5 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 5 }, arr); }
[Fact] public void TestUnsortedSmallArrayIsSorted() { int[] arr = new int[] { 3, 1, 2 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 1, 2, 3 }, arr); }
[Fact] public void TestAlreadySortedArrayRemainsSorted() { int[] arr = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, arr); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] arr = new int[] { 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, arr); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] arr = new int[] { 4, 2, 4, 1, 2, 3, 1, 4, 2, 3 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 1, 1, 2, 2, 2, 3, 3, 4, 4, 4 }, arr); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { int[] arr = new int[] { -3, 5, 0, -10, 8, -1, 2, 7, -6, 4, 1, -2, 9 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { -10, -6, -3, -2, -1, 0, 1, 2, 4, 5, 7, 8, 9 }, arr); }
[Fact] public void TestLargeArrayIsSorted() { int[] arr = Enumerable.Range(0, 100).Select(x => (x * 37) % 101).ToArray(); int[] expected = arr.OrderBy(x => x).ToArray(); Method_id_424.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_424.Sort(null)); }
[Fact] public void TestAllEqualElementsRemainUnchanged() { int[] arr = new int[] { 7, 7, 7, 7, 7, 7 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 7, 7, 7, 7, 7, 7 }, arr); }

    }
}
