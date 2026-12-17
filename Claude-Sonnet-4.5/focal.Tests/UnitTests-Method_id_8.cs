using Xunit;

namespace focal.Tests
{
    public class Method_id_8Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSingleElementArray() { int[] arr = new int[] { 5 }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { 5 }, arr); }
[Fact] internal void TestTwoElementsAlreadySorted() { int[] arr = new int[] { 1, 2 }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] internal void TestTwoElementsNeedSwap() { int[] arr = new int[] { 2, 1 }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] internal void TestMultipleElementsUnsorted() { int[] arr = new int[] { 5, 2, 8, 1, 9 }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { 1, 2, 5, 8, 9 }, arr); }
[Fact] internal void TestMultipleElementsAlreadySorted() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] internal void TestMultipleElementsReverseSorted() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] internal void TestArrayWithDuplicates() { int[] arr = new int[] { 3, 1, 2, 1, 3 }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, arr); }
[Fact] internal void TestArrayWithNegativeNumbers() { int[] arr = new int[] { -5, 3, -1, 0, 2 }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, arr); }
[Fact] internal void TestArrayWithAllSameElements() { int[] arr = new int[] { 7, 7, 7, 7 }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { 7, 7, 7, 7 }, arr); }
[Fact] internal void TestEmptyArray() { int[] arr = new int[] { }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { }, arr); }
[Fact] internal void TestMinPositionEqualsI() { int[] arr = new int[] { 1, 3, 2 }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { 1, 2, 3 }, arr); }

    }
}
