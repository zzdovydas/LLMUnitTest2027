using Xunit;

namespace focal.Tests
{
    public class Method_id_427Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullArrayThrowsNullReferenceException() { int[] arr = null; Assert.Throws<NullReferenceException>(() => Method_id_427.Sort(arr)); }
[Fact] public void TestEmptyArraySortsCorrectly() { int[] arr = new int[0]; Method_id_427.Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSingleElementArraySortsCorrectly() { int[] arr = {5}; Method_id_427.Sort(arr); Assert.Equal(new int[]{5}, arr); }
[Fact] public void TestAlreadySortedArray() { int[] arr = {1, 2, 3, 4, 5}; int[] expected = {1, 2, 3, 4, 5}; Method_id_427.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestReverseSortedArray() { int[] arr = {5, 4, 3, 2, 1}; int[] expected = {1, 2, 3, 4, 5}; Method_id_427.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithDuplicateElements() { int[] arr = {3, 1, 4, 1, 5, 9, 2, 6}; int[] expected = {1, 1, 2, 3, 4, 5, 6, 9}; Method_id_427.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithNegativeNumbers() { int[] arr = {-3, -1, -4, -2}; int[] expected = {-4, -3, -2, -1}; Method_id_427.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithMixedPositiveNegativeZero() { int[] arr = {5, -2, 0, 3, -1}; int[] expected = {-2, -1, 0, 3, 5}; Method_id_427.Sort(arr); Assert.Equal(expected, arr); }

    }
}
