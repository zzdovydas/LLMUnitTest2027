using Xunit;

namespace focal.Tests
{
    public class Method_id_351Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortEmptyArray() { var array = new int[0]; var instance = new Method_id_351(); instance.Sort(array); Assert.Empty(array); }
[Fact] public void TestSortSingleElementArray() { var array = new int[] { 42 }; var instance = new Method_id_351(); instance.Sort(array); Assert.Single(array); Assert.Equal(42, array[0]); }
[Fact] public void TestSortAlreadySortedArray() { var array = new int[] { 1, 2, 3, 4, 5 }; var expected = new int[] { 1, 2, 3, 4, 5 }; var instance = new Method_id_351(); instance.Sort(array); Assert.Equal(expected, array); }
[Fact] public void TestSortReverseSortedArray() { var array = new int[] { 5, 4, 3, 2, 1 }; var expected = new int[] { 1, 2, 3, 4, 5 }; var instance = new Method_id_351(); instance.Sort(array); Assert.Equal(expected, array); }
[Fact] public void TestSortRandomArrayWithDuplicates() { var array = new int[] { 4, 2, 2, 7, 1, 5, 3, 2 }; var expected = new int[] { 1, 2, 2, 2, 3, 4, 5, 7 }; var instance = new Method_id_351(); instance.Sort(array); Assert.Equal(expected, array); }
[Fact] public void TestSortArrayWithNegativeNumbers() { var array = new int[] { -3, 0, 2, -5, 8, -1 }; var expected = new int[] { -5, -3, -1, 0, 2, 8 }; var instance = new Method_id_351(); instance.Sort(array); Assert.Equal(expected, array); }
[Fact] public void TestSortArrayWithAllSameValues() { var array = new int[] { 7, 7, 7, 7 }; var expected = new int[] { 7, 7, 7, 7 }; var instance = new Method_id_351(); instance.Sort(array); Assert.Equal(expected, array); }
[Fact] public void TestSortArrayWithMaxAndMinIntValues() { var array = new int[] { int.MaxValue, int.MinValue, 0, 1, -1 }; var expected = new int[] { int.MinValue, -1, 0, 1, int.MaxValue }; var instance = new Method_id_351(); instance.Sort(array); Assert.Equal(expected, array); }

    }
}
