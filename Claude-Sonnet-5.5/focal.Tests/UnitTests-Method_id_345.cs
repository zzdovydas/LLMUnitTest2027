using Xunit;

namespace focal.Tests
{
    public class Method_id_345Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDifferentCountsReturnsMaxValue() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 1m, 2m }; var arr2 = new List<decimal> { 1m }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(decimal.MaxValue, result); }
[Fact] public void TestEmptyListsReturnsMaxValue() { var instance = new Method_id_345(); var arr1 = new List<decimal>(); var arr2 = new List<decimal>(); var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(decimal.MaxValue, result); }
[Fact] public void TestSingleElementReturnsDifference() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 5m }; var arr2 = new List<decimal> { 3m }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(2m, result); }
[Fact] public void TestMultipleElementsReturnsMinimumDifference() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 10m, 5m, 8m }; var arr2 = new List<decimal> { 3m, 4m, 9m }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(-1m, result); }
[Fact] public void TestMinimumAtFirstElementNotUpdatedLater() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 1m, 10m, 7m }; var arr2 = new List<decimal> { 5m, 5m, 5m }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(-4m, result); }
[Fact] public void TestEqualListsReturnsZero() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 1m, 2m, 3m }; var arr2 = new List<decimal> { 1m, 2m, 3m }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(0m, result); }
[Fact] public void TestAllNegativeDifferencesReturnsSmallest() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 1m, 2m, 3m }; var arr2 = new List<decimal> { 4m, 8m, 5m }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(-6m, result); }

    }
}
