using Xunit;

namespace focal.Tests
{
    public class Method_id_345Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GetMinimalPairwiseDifferenceReturnsMinimalPositiveDifference() { Method_id_345 instance = new Method_id_345(); List<decimal> arr1 = new List<decimal> {10m, 20m, 30m}; List<decimal> arr2 = new List<decimal> {1m, 15m, 25m}; decimal expected = 5m; decimal actual = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(expected, actual); }
[Fact] public void GetMinimalPairwiseDifferenceReturnsMinimalNegativeDifference() { Method_id_345 instance = new Method_id_345(); List<decimal> arr1 = new List<decimal> {10m, 2m, 30m}; List<decimal> arr2 = new List<decimal> {1m, 5m, 25m}; decimal expected = -3m; decimal actual = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(expected, actual); }
[Fact] public void GetMinimalPairwiseDifferenceReturnsZeroDifference() { Method_id_345 instance = new Method_id_345(); List<decimal> arr1 = new List<decimal> {10m, 20m, 30m}; List<decimal> arr2 = new List<decimal> {10m, 15m, 25m}; decimal expected = 0m; decimal actual = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(expected, actual); }
[Fact] public void GetMinimalPairwiseDifferenceReturnsMaxValueWhenCountsDiffer() { Method_id_345 instance = new Method_id_345(); List<decimal> arr1 = new List<decimal> {10m, 20m, 30m}; List<decimal> arr2 = new List<decimal> {1m, 15m}; decimal expected = decimal.MaxValue; decimal actual = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(expected, actual); }
[Fact] public void GetMinimalPairwiseDifferenceReturnsMaxValueWhenSecondListLonger() { Method_id_345 instance = new Method_id_345(); List<decimal> arr1 = new List<decimal> {1m, 2m}; List<decimal> arr2 = new List<decimal> {10m, 20m, 30m}; decimal expected = decimal.MaxValue; decimal actual = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(expected, actual); }
[Fact] public void GetMinimalPairwiseDifferenceReturnsMaxValueForEmptyLists() { Method_id_345 instance = new Method_id_345(); List<decimal> arr1 = new List<decimal>(); List<decimal> arr2 = new List<decimal>(); decimal expected = decimal.MaxValue; decimal actual = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(expected, actual); }
[Fact] public void GetMinimalPairwiseDifferenceWithSingleElementLists() { Method_id_345 instance = new Method_id_345(); List<decimal> arr1 = new List<decimal> {10m}; List<decimal> arr2 = new List<decimal> {3m}; decimal expected = 7m; decimal actual = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(expected, actual); }
[Fact] public void GetMinimalPairwiseDifferenceNullArr1ThrowsNullReferenceException() { Method_id_345 instance = new Method_id_345(); List<decimal> arr1 = null; List<decimal> arr2 = new List<decimal> {1m, 2m}; Assert.Throws<NullReferenceException>(() => instance.GetMinimalPairwiseDifference(arr1, arr2)); }
[Fact] public void GetMinimalPairwiseDifferenceNullArr2ThrowsNullReferenceException() { Method_id_345 instance = new Method_id_345(); List<decimal> arr1 = new List<decimal> {1m, 2m}; List<decimal> arr2 = null; Assert.Throws<NullReferenceException>(() => instance.GetMinimalPairwiseDifference(arr1, arr2)); }
[Fact] public void GetMinimalPairwiseDifferenceReturnsMaxValueWhenOneListEmptyAndOtherNotEmpty() { Method_id_345 instance = new Method_id_345(); List<decimal> arr1 = new List<decimal>(); List<decimal> arr2 = new List<decimal> {1m, 2m}; decimal expected = decimal.MaxValue; decimal actual = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(expected, actual); }

    }
}
