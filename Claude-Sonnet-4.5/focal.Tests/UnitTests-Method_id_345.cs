using Xunit;

namespace focal.Tests
{
    public class Method_id_345Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEqualLengthArraysReturnsMinimalDifference() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 10, 20, 30 }; var arr2 = new List<decimal> { 5, 15, 25 }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(5, result); }
[Fact] internal void TestEqualLengthArraysWithNegativeDifference() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 5, 10, 15 }; var arr2 = new List<decimal> { 10, 20, 30 }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(-15, result); }
[Fact] internal void TestEqualLengthArraysWithMixedDifferences() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 100, 50, 75 }; var arr2 = new List<decimal> { 90, 60, 80 }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(-10, result); }
[Fact] internal void TestUnequalLengthArraysReturnsDecimalMaxValue() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 10, 20, 30 }; var arr2 = new List<decimal> { 5, 15 }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(decimal.MaxValue, result); }
[Fact] internal void TestFirstArrayLongerThanSecond() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 1, 2, 3, 4 }; var arr2 = new List<decimal> { 1, 2, 3 }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(decimal.MaxValue, result); }
[Fact] internal void TestSecondArrayLongerThanFirst() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 1, 2 }; var arr2 = new List<decimal> { 1, 2, 3 }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(decimal.MaxValue, result); }
[Fact] internal void TestEmptyArraysReturnsDecimalMaxValue() { var instance = new Method_id_345(); var arr1 = new List<decimal>(); var arr2 = new List<decimal>(); var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(decimal.MaxValue, result); }
[Fact] internal void TestSingleElementArrays() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 100 }; var arr2 = new List<decimal> { 50 }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(50, result); }
[Fact] internal void TestAllDifferencesPositive() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 100, 200, 300 }; var arr2 = new List<decimal> { 50, 100, 150 }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(50, result); }
[Fact] internal void TestAllDifferencesNegative() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 1, 2, 3 }; var arr2 = new List<decimal> { 10, 20, 30 }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(-27, result); }
[Fact] internal void TestZeroDifference() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 10, 20, 30 }; var arr2 = new List<decimal> { 10, 20, 30 }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(0, result); }
[Fact] internal void TestLargeDecimalValues() { var instance = new Method_id_345(); var arr1 = new List<decimal> { decimal.MaxValue / 2, 1000000 }; var arr2 = new List<decimal> { decimal.MaxValue / 4, 500000 }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(500000, result); }
[Fact] internal void TestMinimalDifferenceAtFirstPosition() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 5, 100, 200 }; var arr2 = new List<decimal> { 4, 50, 100 }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(1, result); }
[Fact] internal void TestMinimalDifferenceAtLastPosition() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 100, 200, 5 }; var arr2 = new List<decimal> { 50, 150, 4 }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(1, result); }
[Fact] internal void TestMinimalDifferenceInMiddlePosition() { var instance = new Method_id_345(); var arr1 = new List<decimal> { 100, 5, 200 }; var arr2 = new List<decimal> { 50, 4, 150 }; var result = instance.GetMinimalPairwiseDifference(arr1, arr2); Assert.Equal(1, result); }

    }
}
