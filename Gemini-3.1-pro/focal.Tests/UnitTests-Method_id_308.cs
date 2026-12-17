using Xunit;

namespace focal.Tests
{
    public class Method_id_308Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SortEmptyArrayReturnsEmptyArray() { var sorter = new Method_id_308(); int[] nums = new int[0]; int[] result = sorter.Sort(nums); Assert.Empty(result); }
[Fact] public void SortSingleElementArrayReturnsSameArray() { var sorter = new Method_id_308(); int[] nums = new int[] { 5 }; int[] result = sorter.Sort(nums); Assert.Equal(new int[] { 5 }, result); }
[Fact] public void SortAlreadySortedArrayReturnsSameArray() { var sorter = new Method_id_308(); int[] nums = new int[] { 1, 2, 3 }; int[] result = sorter.Sort(nums); Assert.Equal(new int[] { 1, 2, 3 }, result); }
[Fact] public void SortUnsortedArrayReturnsSortedArray() { var sorter = new Method_id_308(); int[] nums = new int[] { 4, 1, 3, 2 }; int[] result = sorter.Sort(nums); Assert.Equal(new int[] { 1, 2, 3, 4 }, result); }
[Fact] public void SortArrayWithNegativeNumbersReturnsSortedArray() { var sorter = new Method_id_308(); int[] nums = new int[] { -3, 0, -5, 2, 1 }; int[] result = sorter.Sort(nums); Assert.Equal(new int[] { -5, -3, 0, 1, 2 }, result); }
[Fact] public void SortNullInputThrowsNullReferenceException() { var sorter = new Method_id_308(); Assert.Throws<NullReferenceException>(() => sorter.Sort(null)); }

    }
}
