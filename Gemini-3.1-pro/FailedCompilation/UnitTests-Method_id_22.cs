using Xunit;

namespace focal.Tests
{
    public class Method_id_22Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { var obj = new Method_id_22(); var input = new int[0]; var expected = new int[0]; var result = obj.BubbleSort(input); Assert.Equal(expected, result); }
[Fact] public void TestSortedArrayReturnsSortedArray() { var obj = new Method_id_22(); var input = new int[] { 1, 2, 3, 4, 5 }; var expected = new int[] { 1, 2, 3, 4, 5 }; var result = obj.BubbleSort(input); Assert.Equal(expected, result); }
[Fact] public void TestReverseSortedArrayReturnsSortedArray() { var obj = new Method_id_22(); var input = new int[] { 5, 4, 3, 2, 1 }; var expected = new int[] { 1, 2, 3, 4, 5 }; var result = obj.BubbleSort(input); Assert.Equal(expected, result); }
[Fact] public void TestArrayWithDuplicatesReturnsSortedArray() { var obj = new Method_id_22(); var input = new int[] { 4, 2, 4, 1, 2 }; var expected = new int[] { 1, 2, 2, 4, 4 }; var result = obj.BubbleSort(input); Assert.Equal(expected, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var obj = new Method_id_22(); Assert.Throws<NullReferenceException>(() => obj.BubbleSort(null)); }

    }
}
