using Xunit;

namespace focal.Tests
{
    public class Method_id_428Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] arr = {1, 2, 3, 4, 5}; Method_id_428.Sort(arr); Assert.Equal(new int[] {1, 2, 3, 4, 5}, arr); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] arr = {5, 4, 3, 2, 1}; Method_id_428.Sort(arr); Assert.Equal(new int[] {1, 2, 3, 4, 5}, arr); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] arr = {42}; Method_id_428.Sort(arr); Assert.Equal(new int[] {42}, arr); }
[Fact] public void TestEmptyArrayRemainsUnchanged() { int[] arr = new int[0]; Method_id_428.Sort(arr); Assert.Empty(arr); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] arr = {3, 1, 2, 3, 1}; Method_id_428.Sort(arr); Assert.Equal(new int[] {1, 1, 2, 3, 3}, arr); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { int[] arr = {0, -1, 3, -2, 2}; Method_id_428.Sort(arr); Assert.Equal(new int[] {-2, -1, 0, 2, 3}, arr); }
[Fact] public void TestArrayWithAllElementsEqualRemainsUnchanged() { int[] arr = {5, 5, 5, 5, 5}; Method_id_428.Sort(arr); Assert.Equal(new int[] {5, 5, 5, 5, 5}, arr); }

    }
}
