using Xunit;

namespace focal.Tests
{
    public class Method_id_427Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayRemainsEmpty() { int[] arr = new int[0]; Method_id_427.Sort(arr); Assert.Empty(arr); }
[Fact] internal void TestSingleElementArrayRemainsUnchanged() { int[] arr = new int[] { 5 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 5 }, arr); }
[Fact] internal void TestTwoElementsAlreadySorted() { int[] arr = new int[] { 1, 2 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] internal void TestTwoElementsReverseSorted() { int[] arr = new int[] { 2, 1 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] internal void TestMultipleElementsUnsorted() { int[] arr = new int[] { 5, 2, 8, 1, 9 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 2, 5, 8, 9 }, arr); }
[Fact] internal void TestMultipleElementsAlreadySorted() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] internal void TestMultipleElementsReverseSorted() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] internal void TestArrayWithDuplicates() { int[] arr = new int[] { 3, 1, 2, 3, 1 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, arr); }
[Fact] internal void TestArrayWithAllSameElements() { int[] arr = new int[] { 7, 7, 7, 7 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 7, 7, 7, 7 }, arr); }
[Fact] internal void TestArrayWithNegativeNumbers() { int[] arr = new int[] { -5, 3, -1, 0, 2 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, arr); }
[Fact] internal void TestArrayWithAllNegativeNumbers() { int[] arr = new int[] { -1, -5, -3, -2 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { -5, -3, -2, -1 }, arr); }
[Fact] internal void TestLargerArrayWithMixedOrder() { int[] arr = new int[] { 10, 3, 7, 1, 9, 4, 6, 2, 8, 5 }; Method_id_427.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, arr); }

    }
}
