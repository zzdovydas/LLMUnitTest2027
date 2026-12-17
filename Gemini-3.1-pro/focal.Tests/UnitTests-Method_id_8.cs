using Xunit;

namespace focal.Tests
{
    public class Method_id_8Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsEmpty() { int[] input = new int[0]; Method_id_8.Selection_Sort(input); Assert.Empty(input); }
[Fact] public void TestAlreadySortedArrayRemainsSorted() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_8.Selection_Sort(input); Assert.Equal(expected, input); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_8.Selection_Sort(input); Assert.Equal(expected, input); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] input = new int[] { 3, 1, 2, 3, 1 }; int[] expected = new int[] { 1, 1, 2, 3, 3 }; Method_id_8.Selection_Sort(input); Assert.Equal(expected, input); }
[Fact] public void TestSingleElementArrayRemainsSame() { int[] input = new int[] { 42 }; int[] expected = new int[] { 42 }; Method_id_8.Selection_Sort(input); Assert.Equal(expected, input); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { int[] input = null; Assert.Throws<NullReferenceException>(() => Method_id_8.Selection_Sort(input)); }

    }
}
