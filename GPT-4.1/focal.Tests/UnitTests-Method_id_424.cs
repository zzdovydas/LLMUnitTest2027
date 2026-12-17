using Xunit;

namespace focal.Tests
{
    public class Method_id_424Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayDoesNotThrow() { var arr = new int[0]; Method_id_424.Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { var arr = new int[] { 42 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 42 }, arr); }
[Theory] [InlineData(-3,-2,-1,0)] [InlineData(0,0,0,0)] [InlineData(3,2,1,0)] public void TestArrayIsSortedCorrectly(params int[] values) { var arr = (int[])values.Clone(); Method_id_424.Sort(arr); var expected = arr.OrderBy(x=>x).ToArray(); Assert.Equal(expected, arr); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { var arr = new int[] { 1, 2, 3, 4, 5, 6, 7 }; var expected = (int[])arr.Clone(); Method_id_424.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { var arr = new int[] { 5, 2, 2, 8, 5, 3 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 2, 2, 3, 5, 5, 8 }, arr); }
[Fact] public void TestReverseSortedArrayIsSorted() { var arr = new int[] { 5, 4, 3, 2, 1 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }

    }
}
