using Xunit;

namespace focal.Tests
{
    public class Method_id_353Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArray() { var sorter = new Method_id_353(); int[] array = new int[0]; sorter.Sort(array); int[] expected = new int[0]; Assert.Equal(expected, array); }
[Fact] public void TestSingleElementArray() { var sorter = new Method_id_353(); int[] array = { 42 }; sorter.Sort(array); int[] expected = { 42 }; Assert.Equal(expected, array); }
[Fact] public void TestAlreadySortedArray() { var sorter = new Method_id_353(); int[] array = { 1, 2, 3, 4, 5 }; sorter.Sort(array); int[] expected = { 1, 2, 3, 4, 5 }; Assert.Equal(expected, array); }
[Fact] public void TestReverseSortedArray() { var sorter = new Method_id_353(); int[] array = { 5, 4, 3, 2, 1 }; sorter.Sort(array); int[] expected = { 1, 2, 3, 4, 5 }; Assert.Equal(expected, array); }
[Fact] public void TestUnsortedArray() { var sorter = new Method_id_353(); int[] array = { 3, 1, 4, 1, 5, 9, 2, 6 }; sorter.Sort(array); int[] expected = { 1, 1, 2, 3, 4, 5, 6, 9 }; Assert.Equal(expected, array); }
[Fact] public void TestArrayWithDuplicates() { var sorter = new Method_id_353(); int[] array = { 5, 2, 8, 2, 5, 1 }; sorter.Sort(array); int[] expected = { 1, 2, 2, 5, 5, 8 }; Assert.Equal(expected, array); }
[Fact] public void TestArrayWithAllSameElements() { var sorter = new Method_id_353(); int[] array = { 7, 7, 7, 7, 7 }; sorter.Sort(array); int[] expected = { 7, 7, 7, 7, 7 }; Assert.Equal(expected, array); }
[Fact] public void TestArrayWithLargePositiveNumbers() { var sorter = new Method_id_353(); int[] array = { int.MaxValue, 1000, 1, 500000 }; sorter.Sort(array); int[] expected = { 1, 1000, 500000, int.MaxValue }; Assert.Equal(expected, array); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var sorter = new Method_id_353(); int[] array = null; Assert.Throws<NullReferenceException>(() => sorter.Sort(array)); }

    }
}
