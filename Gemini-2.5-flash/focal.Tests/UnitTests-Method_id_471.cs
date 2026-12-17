using Xunit;

namespace focal.Tests
{
    public class Method_id_471Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortNullArrayThrowsNullReferenceException() { int[] inputArray = null; Assert.Throws<NullReferenceException>(() => Method_id_471.sort(inputArray)); }
[Fact] public void TestSortEmptyArray() { int[] inputArray = new int[0]; Method_id_471.sort(inputArray); Assert.Empty(inputArray); }
[Fact] public void TestSortSingleElementArray() { int[] inputArray = { 5 }; int[] expectedArray = { 5 }; Method_id_471.sort(inputArray); Assert.Equal(expectedArray, inputArray); }
[Fact] public void TestSortAlreadySortedArray() { int[] inputArray = { 1, 2, 3, 4, 5 }; int[] expectedArray = { 1, 2, 3, 4, 5 }; Method_id_471.sort(inputArray); Assert.Equal(expectedArray, inputArray); }
[Fact] public void TestSortReverseSortedArray() { int[] inputArray = { 5, 4, 3, 2, 1 }; int[] expectedArray = { 1, 2, 3, 4, 5 }; Method_id_471.sort(inputArray); Assert.Equal(expectedArray, inputArray); }
[Fact] public void TestSortArrayWithDuplicates() { int[] inputArray = { 3, 1, 4, 1, 5, 9, 2, 6, 5, 3 }; int[] expectedArray = { 1, 1, 2, 3, 3, 4, 5, 5, 6, 9 }; Method_id_471.sort(inputArray); Assert.Equal(expectedArray, inputArray); }
[Fact] public void TestSortArrayWithNegativeNumbers() { int[] inputArray = { -5, -2, -8, -1, -3 }; int[] expectedArray = { -8, -5, -3, -2, -1 }; Method_id_471.sort(inputArray); Assert.Equal(expectedArray, inputArray); }
[Fact] public void TestSortMixedNumbersArray() { int[] inputArray = { 0, -5, 10, -2, 7, 0, 3 }; int[] expectedArray = { -5, -2, 0, 0, 3, 7, 10 }; Method_id_471.sort(inputArray); Assert.Equal(expectedArray, inputArray); }
[Fact] public void TestSortRandomOrderArray() { int[] inputArray = { 7, 2, 9, 1, 5, 8, 3, 6, 4 }; int[] expectedArray = { 1, 2, 3, 4, 5, 6, 7, 8, 9 }; Method_id_471.sort(inputArray); Assert.Equal(expectedArray, inputArray); }

    }
}
