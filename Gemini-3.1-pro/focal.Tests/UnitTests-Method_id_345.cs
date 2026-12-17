using Xunit;

namespace focal.Tests
{
    public class Method_id_345Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSameLengthListsReturnMinimalDifference() { var sut = new Method_id_345(); var list1 = new System.Collections.Generic.List<decimal> { 10m, 20m, 30m }; var list2 = new System.Collections.Generic.List<decimal> { 5m, 25m, 10m }; var result = sut.GetMinimalPairwiseDifference(list1, list2); Assert.Equal(-5m, result); }
[Fact] public void TestDifferentLengthListsReturnMaxValue() { var sut = new Method_id_345(); var list1 = new System.Collections.Generic.List<decimal> { 10m, 20m }; var list2 = new System.Collections.Generic.List<decimal> { 5m }; var result = sut.GetMinimalPairwiseDifference(list1, list2); Assert.Equal(decimal.MaxValue, result); }
[Fact] public void TestEmptyListsReturnMaxValue() { var sut = new Method_id_345(); var list1 = new System.Collections.Generic.List<decimal>(); var list2 = new System.Collections.Generic.List<decimal>(); var result = sut.GetMinimalPairwiseDifference(list1, list2); Assert.Equal(decimal.MaxValue, result); }
[Fact] public void TestSingleElementListsReturnDifference() { var sut = new Method_id_345(); var list1 = new System.Collections.Generic.List<decimal> { 7.5m }; var list2 = new System.Collections.Generic.List<decimal> { 2.5m }; var result = sut.GetMinimalPairwiseDifference(list1, list2); Assert.Equal(5.0m, result); }
[Fact] public void TestNullArr1ThrowsNullReferenceException() { var sut = new Method_id_345(); System.Collections.Generic.List<decimal> list1 = null; var list2 = new System.Collections.Generic.List<decimal>(); Assert.Throws<System.NullReferenceException>(() => sut.GetMinimalPairwiseDifference(list1, list2)); }
[Fact] public void TestNullArr2ThrowsNullReferenceException() { var sut = new Method_id_345(); var list1 = new System.Collections.Generic.List<decimal>(); System.Collections.Generic.List<decimal> list2 = null; Assert.Throws<System.NullReferenceException>(() => sut.GetMinimalPairwiseDifference(list1, list2)); }

    }
}
