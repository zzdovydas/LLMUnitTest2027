using Xunit;

namespace focal.Tests
{
    public class Method_id_18Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { int[] inputArray = new int[0]; int[] expected = new int[0]; int[] result = Method_id_18.BubbleSortMin(inputArray); Assert.Equal(expected, result); }
[Fact] public void TestSingleElementReturnsSameArray() { int[] inputArray = new int[] { 5 }; int[] expected = new int[] { 5 }; int[] result = Method_id_18.BubbleSortMin(inputArray); Assert.Equal(expected, result); }
[Fact] public void TestAlreadySortedDescendingReturnsSameOrder() { int[] inputArray = new int[] { 5, 3, 1 }; int[] expected = new int[] { 5, 3, 1 }; int[] result = Method_id_18.BubbleSortMin(inputArray); Assert.Equal(expected, result); }
[Fact] public void TestSortedAscendingReturnsDescendingOrder() { int[] inputArray = new int[] { 1, 3, 5 }; int[] expected = new int[] { 5, 3, 1 }; int[] result = Method_id_18.BubbleSortMin(inputArray); Assert.Equal(expected, result); }
[Fact] public void TestWithDuplicatesReturnsDescendingOrder() { int[] inputArray = new int[] { 2, 2, 1, 3, 3 }; int[] expected = new int[] { 3, 3, 2, 2, 1 }; int[] result = Method_id_18.BubbleSortMin(inputArray); Assert.Equal(expected, result); }
[Fact] public void TestNegativeNumbersReturnsDescendingOrder() { int[] inputArray = new int[] { -1, -5, -3, 0 }; int[] expected = new int[] { 0, -1, -3, -5 }; int[] result = Method_id_18.BubbleSortMin(inputArray); Assert.Equal(expected, result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { int[] inputArray = null; Assert.Throws<NullReferenceException>(() => Method_id_18.BubbleSortMin(inputArray)); }

    }
}
