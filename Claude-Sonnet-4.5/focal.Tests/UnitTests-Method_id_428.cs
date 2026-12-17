using Xunit;

namespace focal.Tests
{
    public class Method_id_428Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayDoesNotThrow() { int[] arr = new int[0]; Method_id_428.Sort(arr); Assert.Empty(arr); }
[Fact] internal void TestSingleElementArrayRemainsSame() { int[] arr = new int[] { 5 }; Method_id_428.Sort(arr); Assert.Single(arr); Assert.Equal(5, arr[0]); }
[Fact] internal void TestTwoElementsAlreadySorted() { int[] arr = new int[] { 1, 2 }; Method_id_428.Sort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] internal void TestTwoElementsNeedsSorting() { int[] arr = new int[] { 2, 1 }; Method_id_428.Sort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] internal void TestMultipleElementsUnsorted() { int[] arr = new int[] { 5, 3, 8, 1, 9, 2 }; Method_id_428.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 5, 8, 9 }, arr); }
[Fact] internal void TestMultipleElementsAlreadySorted() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; Method_id_428.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] internal void TestMultipleElementsReverseSorted() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; Method_id_428.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] internal void TestArrayWithDuplicates() { int[] arr = new int[] { 3, 1, 3, 2, 1 }; Method_id_428.Sort(arr); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, arr); }
[Fact] internal void TestArrayWithAllSameElements() { int[] arr = new int[] { 5, 5, 5, 5 }; Method_id_428.Sort(arr); Assert.Equal(new int[] { 5, 5, 5, 5 }, arr); }
[Fact] internal void TestArrayWithNegativeNumbers() { int[] arr = new int[] { -3, 5, -1, 0, 2 }; Method_id_428.Sort(arr); Assert.Equal(new int[] { -3, -1, 0, 2, 5 }, arr); }
[Fact] internal void TestArrayWithAllNegativeNumbers() { int[] arr = new int[] { -1, -5, -3, -2 }; Method_id_428.Sort(arr); Assert.Equal(new int[] { -5, -3, -2, -1 }, arr); }
[Fact] internal void TestMinimumAtEnd() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; Method_id_428.Sort(arr); Assert.Equal(1, arr[0]); }
[Fact] internal void TestMinimumAtBeginning() { int[] arr = new int[] { 1, 5, 3, 4, 2 }; Method_id_428.Sort(arr); Assert.Equal(1, arr[0]); }

    }
}
