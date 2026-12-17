using Xunit;

namespace focal.Tests
{
    public class Method_id_345Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GetMinimalPairwiseDifferenceReturnsMinDifferenceWhenCountsAreEqual() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 5m, 2m, 3m }; var arr2 = new List<decimal> { 1m, 3m, 1m }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(-1m, result); }
[Fact] public void GetMinimalPairwiseDifferenceReturnsDecimalMaxValueWhenCountsAreNotEqual() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 1m, 2m }; var arr2 = new List<decimal> { 3m }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(decimal.MaxValue, result); }
[Fact] public void GetMinimalPairwiseDifferenceReturnsDecimalMaxValueForEmptyLists() { var instance = new Method_id_345(); var arr1 = new List<decimal>(); var arr2 = new List<decimal>(); var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(decimal.MaxValue, result); }
[Fact] public void GetMinimalPairwiseDifferenceReturnsZeroWhenDifferencesAreZero() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 2m, 2m, 2m }; var arr2 = new List<decimal> { 2m, 2m, 2m }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(0m, result); }
[Fact] public void GetMinimalPairwiseDifferenceWorksWithNegativeNumbers() { var instance = new Method_id_345(); var arr1 = new List<decimal> { -1m, -2m, -3m }; var arr2 = new List<decimal> { -4m, -1m, -2m }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(-2m, result); }

    }
}
