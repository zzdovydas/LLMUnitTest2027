using Xunit;

namespace focal.Tests
{
    public class Method_id_306Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSortEmptyArray() { var method = new Method_id_306(); int[] arr = new int[0]; method.Sort(arr); Assert.Empty(arr); }
[Fact] internal void TestSortSingleElementArray() { var method = new Method_id_306(); int[] arr = new int[] { 5 }; method.Sort(arr); Assert.Equal(new int[] { 5 }, arr); }
[Fact] internal void TestSortTwoElementsAlreadySorted() { var method = new Method_id_306(); int[] arr = new int[] { 1, 2 }; method.Sort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] internal void TestSortTwoElementsReversed() { var method = new Method_id_306(); int[] arr = new int[] { 2, 1 }; method.Sort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] internal void TestSortAlreadySortedArray() { var method = new Method_id_306(); int[] arr = new int[] { 1, 2, 3, 4, 5 }; method.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] internal void TestSortReverseSortedArray() { var method = new Method_id_306(); int[] arr = new int[] { 5, 4, 3, 2, 1 }; method.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] internal void TestSortUnsortedArray() { var method = new Method_id_306(); int[] arr = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; method.Sort(arr); Assert.Equal(new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }, arr); }
[Fact] internal void TestSortArrayWithDuplicates() { var method = new Method_id_306(); int[] arr = new int[] { 5, 2, 2, 8, 2, 5 }; method.Sort(arr); Assert.Equal(new int[] { 2, 2, 2, 5, 5, 8 }, arr); }
[Fact] internal void TestSortArrayWithNegativeNumbers() { var method = new Method_id_306(); int[] arr = new int[] { -1, -5, 3, 0, -2 }; method.Sort(arr); Assert.Equal(new int[] { -5, -2, -1, 0, 3 }, arr); }
[Fact] internal void TestSortArrayWithAllSameElements() { var method = new Method_id_306(); int[] arr = new int[] { 7, 7, 7, 7 }; method.Sort(arr); Assert.Equal(new int[] { 7, 7, 7, 7 }, arr); }
[Fact] internal void TestSortThreeElementsUnsorted() { var method = new Method_id_306(); int[] arr = new int[] { 3, 1, 2 }; method.Sort(arr); Assert.Equal(new int[] { 1, 2, 3 }, arr); }
[Fact] internal void TestSortArrayWithMinAndMaxValues() { var method = new Method_id_306(); int[] arr = new int[] { int.MaxValue, int.MinValue, 0 }; method.Sort(arr); Assert.Equal(new int[] { int.MinValue, 0, int.MaxValue }, arr); }

    }
}
