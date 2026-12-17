using Xunit;

namespace focal.Tests
{
    public class Method_id_26Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortEmptyArray() { int[] inputArray = new int[0]; Method_id_26.Sort(inputArray); Assert.Empty(inputArray); }
[Fact] public void TestSortSingleElementArray() { int[] inputArray = new int[] { 5 }; Method_id_26.Sort(inputArray); Assert.Single(inputArray, 5); }
[Fact] public void TestSortAlreadySortedArray() { int[] inputArray = new int[] { 1, 2, 3, 4, 5 }; Method_id_26.Sort(inputArray); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, inputArray); }
[Fact] public void TestSortReverseSortedArray() { int[] inputArray = new int[] { 5, 4, 3, 2, 1 }; Method_id_26.Sort(inputArray); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, inputArray); }
[Fact] public void TestSortUnsortedArrayWithDuplicates() { int[] inputArray = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; Method_id_26.Sort(inputArray); Assert.Equal(new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }, inputArray); }
[Fact] public void TestSortArrayWithNegativeNumbers() { int[] inputArray = new int[] { -5, 0, -2, 3, 1 }; Method_id_26.Sort(inputArray); Assert.Equal(new int[] { -5, -2, 0, 1, 3 }, inputArray); }
[Fact] public void TestSortNullArrayThrowsNullReferenceException() { int[] inputArray = null; Assert.Throws<NullReferenceException>(() => Method_id_26.Sort(inputArray)); }

    }
}
