using Xunit;

namespace focal.Tests
{
    public class Method_id_308Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayReturnsEmptyArray() { var instance = new Method_id_308(); int[] nums = new int[0]; int[] result = instance.Sort(nums); Assert.Empty(result); }
[Fact] internal void TestSingleElementArrayReturnsSameArray() { var instance = new Method_id_308(); int[] nums = new int[] { 5 }; int[] result = instance.Sort(nums); Assert.Equal(new int[] { 5 }, result); }
[Fact] internal void TestTwoElementsAlreadySortedReturnsSameOrder() { var instance = new Method_id_308(); int[] nums = new int[] { 1, 2 }; int[] result = instance.Sort(nums); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] internal void TestTwoElementsUnsortedReturnsSortedArray() { var instance = new Method_id_308(); int[] nums = new int[] { 2, 1 }; int[] result = instance.Sort(nums); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] internal void TestMultipleElementsUnsortedReturnsSortedArray() { var instance = new Method_id_308(); int[] nums = new int[] { 5, 2, 8, 1, 9 }; int[] result = instance.Sort(nums); Assert.Equal(new int[] { 1, 2, 5, 8, 9 }, result); }
[Fact] internal void TestMultipleElementsAlreadySortedReturnsSameArray() { var instance = new Method_id_308(); int[] nums = new int[] { 1, 2, 3, 4, 5 }; int[] result = instance.Sort(nums); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestMultipleElementsReverseSortedReturnsSortedArray() { var instance = new Method_id_308(); int[] nums = new int[] { 5, 4, 3, 2, 1 }; int[] result = instance.Sort(nums); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestArrayWithDuplicatesReturnsSortedArray() { var instance = new Method_id_308(); int[] nums = new int[] { 3, 1, 4, 1, 5, 9, 2, 6, 5 }; int[] result = instance.Sort(nums); Assert.Equal(new int[] { 1, 1, 2, 3, 4, 5, 5, 6, 9 }, result); }
[Fact] internal void TestArrayWithAllSameElementsReturnsSameArray() { var instance = new Method_id_308(); int[] nums = new int[] { 7, 7, 7, 7 }; int[] result = instance.Sort(nums); Assert.Equal(new int[] { 7, 7, 7, 7 }, result); }
[Fact] internal void TestArrayWithNegativeNumbersReturnsSortedArray() { var instance = new Method_id_308(); int[] nums = new int[] { -5, 3, -1, 7, -9, 2 }; int[] result = instance.Sort(nums); Assert.Equal(new int[] { -9, -5, -1, 2, 3, 7 }, result); }
[Fact] internal void TestArrayWithMixedPositiveNegativeAndZeroReturnsSortedArray() { var instance = new Method_id_308(); int[] nums = new int[] { 0, -3, 5, -1, 2, 0 }; int[] result = instance.Sort(nums); Assert.Equal(new int[] { -3, -1, 0, 0, 2, 5 }, result); }
[Fact] internal void TestLargeArrayReturnsSortedArray() { var instance = new Method_id_308(); int[] nums = new int[] { 10, 9, 8, 7, 6, 5, 4, 3, 2, 1, 0 }; int[] result = instance.Sort(nums); Assert.Equal(new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, result); }

    }
}
