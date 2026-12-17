using Xunit;

namespace focal.Tests
{
    public class Method_id_306Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsEmpty() { var sorter = new Method_id_306(); var arr = new int[0]; sorter.Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSingleElementArrayUnchanged() { var sorter = new Method_id_306(); var arr = new int[] { 5 }; sorter.Sort(arr); Assert.Equal(new int[] { 5 }, arr); }
[Fact] public void TestAlreadySortedArrayUnchanged() { var sorter = new Method_id_306(); var arr = new int[] { 1, 2, 3, 4 }; sorter.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4 }, arr); }
[Fact] public void TestInnerLoopShiftsElement() { var sorter = new Method_id_306(); var arr = new int[] { 1, 3, 2 }; sorter.Sort(arr); Assert.Equal(new int[] { 1, 2, 3 }, arr); }
[Fact] public void TestFirstElementNotShiftedWhenKeyIsSmaller() { var sorter = new Method_id_306(); var arr = new int[] { 3, 1 }; sorter.Sort(arr); Assert.Equal(new int[] { 3, 1 }, arr); }
[Fact] public void TestUnsortedArrayFirstElementLargest() { var sorter = new Method_id_306(); var arr = new int[] { 5, 2, 4, 1 }; sorter.Sort(arr); Assert.Equal(new int[] { 5, 1, 2, 4 }, arr); }
[Fact] public void TestReverseOrderAfterFirstElementSorted() { var sorter = new Method_id_306(); var arr = new int[] { 1, 4, 3, 2 }; sorter.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4 }, arr); }
[Fact] public void TestDuplicateValues() { var sorter = new Method_id_306(); var arr = new int[] { 1, 2, 2, 1 }; sorter.Sort(arr); Assert.Equal(new int[] { 1, 1, 2, 2 }, arr); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var sorter = new Method_id_306(); Assert.Throws<NullReferenceException>(() => sorter.Sort(null)); }

    }
}
