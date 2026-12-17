using Xunit;

namespace focal.Tests
{
    public class Method_id_468Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SortNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_468.sort(null)); }
[Fact] public void SortEmptyArrayLeavesArrayEmpty() { var array = new int[0]; var expected = new int[0]; Method_id_468.sort(array); Assert.Equal(expected, array); }
[Fact] public void SortSingleElementArrayLeavesElementUnchanged() { var array = new[] { 42 }; var expected = new[] { 42 }; Method_id_468.sort(array); Assert.Equal(expected, array); }
[Fact] public void SortAlreadySortedArrayLeavesOrderUnchanged() { var array = new[] { -5, -1, 0, 3, 8, 12 }; var expected = new[] { -5, -1, 0, 3, 8, 12 }; Method_id_468.sort(array); Assert.Equal(expected, array); }
[Fact] public void SortReverseOrderedArrayIntoAscendingOrder() { var array = new[] { 5, 4, 3, 2, 1 }; var expected = new[] { 1, 2, 3, 4, 5 }; Method_id_468.sort(array); Assert.Equal(expected, array); }
[Fact] public void SortArrayWithDuplicateValuesIntoAscendingOrder() { var array = new[] { 3, 1, 2, 1, 3, 0, 2, 0 }; var expected = new[] { 0, 0, 1, 1, 2, 2, 3, 3 }; Method_id_468.sort(array); Assert.Equal(expected, array); }
[Fact] public void SortArrayWithNegativeAndBoundaryValuesIntoAscendingOrder() { var array = new[] { int.MaxValue, 0, int.MinValue, -1, int.MaxValue, int.MinValue }; var expected = new[] { int.MinValue, int.MinValue, -1, 0, int.MaxValue, int.MaxValue }; Method_id_468.sort(array); Assert.Equal(expected, array); }

    }
}
