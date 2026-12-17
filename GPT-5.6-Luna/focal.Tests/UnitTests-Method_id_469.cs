using Xunit;

namespace focal.Tests
{
    public class Method_id_469Tests
    {
        // Generated tests will be inserted below.
        [Fact] void MergeInterleavedSubarraysSortsInPlace() { var array = new[] { 1, 4, 7, 2, 5, 8 }; var low = 0; var mid = 2; var high = 5; Method_id_469.merge(array, low, high, mid); Assert.Equal(new[] { 1, 2, 4, 5, 7, 8 }, array); }
[Fact] void MergeWhenRightSubarrayIsConsumedCopiesRemainingLeftValues() { var array = new[] { 6, 7, 8, 1, 2, 3 }; var low = 0; var mid = 2; var high = 5; Method_id_469.merge(array, low, high, mid); Assert.Equal(new[] { 1, 2, 3, 6, 7, 8 }, array); }
[Fact] void MergeWhenLeftSubarrayIsConsumedCopiesRemainingRightValues() { var array = new[] { 1, 2, 3, 6, 7, 8 }; var low = 0; var mid = 2; var high = 5; Method_id_469.merge(array, low, high, mid); Assert.Equal(new[] { 1, 2, 3, 6, 7, 8 }, array); }
[Fact] void MergeEqualBoundaryValuesPreservesSortedOrder() { var array = new[] { 1, 2, 2, 3 }; var low = 0; var mid = 1; var high = 3; Method_id_469.merge(array, low, high, mid); Assert.Equal(new[] { 1, 2, 2, 3 }, array); }
[Fact] void MergeSingleElementRangeLeavesArrayUnchanged() { var array = new[] { 9 }; var low = 0; var mid = 0; var high = 0; Method_id_469.merge(array, low, high, mid); Assert.Equal(new[] { 9 }, array); }
[Fact] void MergeSubrangeSortsOnlySelectedRange() { var array = new[] { 99, 1, 4, 2, 3, 88 }; var low = 1; var mid = 2; var high = 4; Method_id_469.merge(array, low, high, mid); Assert.Equal(new[] { 99, 1, 2, 3, 4, 88 }, array); }

    }
}
