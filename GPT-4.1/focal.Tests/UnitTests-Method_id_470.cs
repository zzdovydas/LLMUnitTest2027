using Xunit;

namespace focal.Tests
{
    public class Method_id_470Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void PartitionAllElementsLessThanPivotSwapsNothing() { int[] arr = {1,2,3,4,5}; int result = Method_id_470.partition(arr, 0, 4); Assert.Equal(5, result); Assert.Equal(new int[]{1,2,3,4,5}, arr); }
[Fact] public void PartitionAllElementsGreaterThanPivotSwapsNothing() { int[] arr = {5,6,7,8,9}; int result = Method_id_470.partition(arr, 0, 4); Assert.Equal(0, result); Assert.Equal(new int[]{5,6,7,8,9}, arr); }
[Fact] public void PartitionSomeSwapsOccur() { int[] arr = {9,8,7,6,5}; int result = Method_id_470.partition(arr, 0, 4); Assert.True(result > 0 && result <= 4); Assert.Contains(5, arr); }
[Fact] public void PartitionWithDuplicatesProcessesCorrectly() { int[] arr = {2, 3, 2, 3, 2}; int result = Method_id_470.partition(arr, 0, 4); Assert.True(result > 0 && result <= 5); Assert.Equal(5, arr.Length); }
[Fact] public void PartitionSingleElementArrayReturnsOne() { int[] arr = {7}; int result = Method_id_470.partition(arr, 0, 0); Assert.Equal(1, result); Assert.Equal(new int[]{7}, arr); }
[Fact] public void PartitionLowEqualsHighSingleCallsNoChange() { int[] arr = {10, 20, 30}; int result = Method_id_470.partition(arr, 1, 1); Assert.Equal(2, result); Assert.Equal(new int[]{10, 20, 30}, arr); }
[Fact] public void PartitionPivotIsLowestSwapsAll() { int[] arr = {5,4,3,2,1}; int result = Method_id_470.partition(arr, 0, 4); Assert.True(result > 0 && result <= 5); }
[Fact] public void PartitionHighLessThanLowReturnsLow() { int[] arr = {15, 10, 5}; int result = Method_id_470.partition(arr, 2, 1); Assert.Equal(2, result); Assert.Equal(new int[]{15,10,5}, arr); }

    }
}
