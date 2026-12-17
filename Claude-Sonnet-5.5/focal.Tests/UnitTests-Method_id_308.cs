using Xunit;

namespace focal.Tests
{
    public class Method_id_308Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { var sorter = new Method_id_308(); int[] input = new int[0]; int[] result = sorter.Sort(input); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayReturnsSame() { var sorter = new Method_id_308(); int[] input = new int[] { 5 }; int[] result = sorter.Sort(input); Assert.Equal(new int[] { 5 }, result); }
[Fact] public void TestUnsortedArrayReturnsSorted() { var sorter = new Method_id_308(); int[] input = new int[] { 5, 3, 8, 1, 2 }; int[] result = sorter.Sort(input); Assert.Equal(new int[] { 1, 2, 3, 5, 8 }, result); }
[Fact] public void TestAlreadySortedArrayRemainsSame() { var sorter = new Method_id_308(); int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = sorter.Sort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestReverseSortedArrayReturnsSorted() { var sorter = new Method_id_308(); int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] result = sorter.Sort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestArrayWithDuplicatesReturnsSorted() { var sorter = new Method_id_308(); int[] input = new int[] { 3, 1, 2, 3, 1 }; int[] result = sorter.Sort(input); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, result); }
[Fact] public void TestArrayWithNegativeNumbersReturnsSorted() { var sorter = new Method_id_308(); int[] input = new int[] { -1, 5, -10, 0, 3 }; int[] result = sorter.Sort(input); Assert.Equal(new int[] { -10, -1, 0, 3, 5 }, result); }
[Fact] public void TestSortModifiesAndReturnsSameArrayInstance() { var sorter = new Method_id_308(); int[] input = new int[] { 2, 1 }; int[] result = sorter.Sort(input); Assert.Same(input, result); Assert.Equal(new int[] { 1, 2 }, input); }
[Fact] public void TestNullInputThrowsNullReferenceException() { var sorter = new Method_id_308(); Assert.Throws<NullReferenceException>(() => sorter.Sort(null)); }

    }
}
