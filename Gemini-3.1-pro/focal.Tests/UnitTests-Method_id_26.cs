using Xunit;

namespace focal.Tests
{
    public class Method_id_26Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortEmptyArray() { int[] inputArray = new int[0]; int[] expectedArray = new int[0]; Method_id_26.Sort(inputArray); Assert.Equal(expectedArray, inputArray); }
[Fact] public void TestSortSingleElementArray() { int[] inputArray = new int[] { 5 }; int[] expectedArray = new int[] { 5 }; Method_id_26.Sort(inputArray); Assert.Equal(expectedArray, inputArray); }
[Fact] public void TestSortAlreadySortedArray() { int[] inputArray = new int[] { 1, 2, 3, 4, 5 }; int[] expectedArray = new int[] { 1, 2, 3, 4, 5 }; Method_id_26.Sort(inputArray); Assert.Equal(expectedArray, inputArray); }
[Fact] public void TestSortReverseSortedArray() { int[] inputArray = new int[] { 5, 4, 3, 2, 1 }; int[] expectedArray = new int[] { 1, 2, 3, 4, 5 }; Method_id_26.Sort(inputArray); Assert.Equal(expectedArray, inputArray); }
[Fact] public void TestSortArrayWithDuplicates() { int[] inputArray = new int[] { 4, 2, 4, 1, 2 }; int[] expectedArray = new int[] { 1, 2, 2, 4, 4 }; Method_id_26.Sort(inputArray); Assert.Equal(expectedArray, inputArray); }
[Fact] public void TestSortArrayWithNegativeNumbers() { int[] inputArray = new int[] { -1, -5, 3, 0, -2 }; int[] expectedArray = new int[] { -5, -2, -1, 0, 3 }; Method_id_26.Sort(inputArray); Assert.Equal(expectedArray, inputArray); }
[Fact] public void TestSortNullInputThrowsNullReferenceException() { int[] inputArray = null; Assert.Throws<NullReferenceException>(() => Method_id_26.Sort(inputArray)); }
[Fact] public void TestSortArrayWithAllSameElements() { int[] inputArray = new int[] { 2, 2, 2, 2 }; int[] expectedArray = new int[] { 2, 2, 2, 2 }; Method_id_26.Sort(inputArray); Assert.Equal(expectedArray, inputArray); }

    }
}
