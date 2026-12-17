using Xunit;

namespace focal.Tests
{
    public class Method_id_308Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortNullInputThrowsNullReferenceException() { Method_id_308 instance = new Method_id_308(); int[] nums = null; Assert.Throws<NullReferenceException>(() => instance.Sort(nums)); }
[Fact] public void TestSortEmptyArrayReturnsEmptyArray() { Method_id_308 instance = new Method_id_308(); int[] nums = new int[0]; int[] expected = new int[0]; int[] actual = instance.Sort(nums); Assert.Equal(expected, actual); }
[Fact] public void TestSortSingleElementArrayReturnsSameArray() { Method_id_308 instance = new Method_id_308(); int[] nums = {5}; int[] expected = {5}; int[] actual = instance.Sort(nums); Assert.Equal(expected, actual); }
[Fact] public void TestSortAlreadySortedArrayReturnsSameArray() { Method_id_308 instance = new Method_id_308(); int[] nums = {1, 2, 3, 4, 5}; int[] expected = {1, 2, 3, 4, 5}; int[] actual = instance.Sort(nums); Assert.Equal(expected, actual); }
[Fact] public void TestSortReverseSortedArrayReturnsSortedArray() { Method_id_308 instance = new Method_id_308(); int[] nums = {5, 4, 3, 2, 1}; int[] expected = {1, 2, 3, 4, 5}; int[] actual = instance.Sort(nums); Assert.Equal(expected, actual); }
[Fact] public void TestSortArrayWithDuplicatesReturnsSortedArray() { Method_id_308 instance = new Method_id_308(); int[] nums = {3, 1, 4, 1, 5, 9, 2, 6}; int[] expected = {1, 1, 2, 3, 4, 5, 6, 9}; int[] actual = instance.Sort(nums); Assert.Equal(expected, actual); }
[Fact] public void TestSortArrayWithNegativeNumbersReturnsSortedArray() { Method_id_308 instance = new Method_id_308(); int[] nums = {-3, -1, -5, -2}; int[] expected = {-5, -3, -2, -1}; int[] actual = instance.Sort(nums); Assert.Equal(expected, actual); }
[Fact] public void TestSortArrayWithMixedNumbersReturnsSortedArray() { Method_id_308 instance = new Method_id_308(); int[] nums = {0, -5, 10, -2, 7, 1}; int[] expected = {-5, -2, 0, 1, 7, 10}; int[] actual = instance.Sort(nums); Assert.Equal(expected, actual); }
[Fact] public void TestSortUnsortedArrayReturnsSortedArray() { Method_id_308 instance = new Method_id_308(); int[] nums = {4, 2, 1, 3}; int[] expected = {1, 2, 3, 4}; int[] actual = instance.Sort(nums); Assert.Equal(expected, actual); }

    }
}
