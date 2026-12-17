using Xunit;

namespace focal.Tests
{
    public class Method_id_401Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyListReturnsEmptyList() { var data = new List<int>(); var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Empty(result); }
[Fact] public void TestSingleElementListReturnsEmptyList() { var data = new List<int> { 5 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Empty(result); }
[Fact] public void TestTwoElementsWithPositiveAndNegativePair() { var data = new List<int> { 3, -3 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(2, result.Count); Assert.Equal(-3, result[0]); Assert.Equal(3, result[1]); }
[Fact] public void TestTwoElementsWithNegativeAndPositivePair() { var data = new List<int> { -3, 3 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(2, result.Count); Assert.Equal(-3, result[0]); Assert.Equal(3, result[1]); }
[Fact] public void TestMultiplePairsSortedByAbsoluteValue() { var data = new List<int> { 5, -5, 2, -2 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(4, result.Count); Assert.Equal(-2, result[0]); Assert.Equal(2, result[1]); Assert.Equal(-5, result[2]); Assert.Equal(5, result[3]); }
[Fact] public void TestMultiplePairsUnsortedOrder() { var data = new List<int> { -5, 5, -2, 2 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(4, result.Count); Assert.Equal(-2, result[0]); Assert.Equal(2, result[1]); Assert.Equal(-5, result[2]); Assert.Equal(5, result[3]); }
[Fact] public void TestPairWithLargerAbsoluteValueFirst() { var data = new List<int> { 10, -10, 1, -1 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(4, result.Count); Assert.Equal(-1, result[0]); Assert.Equal(1, result[1]); Assert.Equal(-10, result[2]); Assert.Equal(10, result[3]); }
[Fact] public void TestNoMatchingPairsReturnsEmptyList() { var data = new List<int> { 1, 2, 3 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Empty(result); }
[Fact] public void TestMixedPairsAndNonPairs() { var data = new List<int> { 1, -1, 2, 3 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(2, result.Count); Assert.Equal(-1, result[0]); Assert.Equal(1, result[1]); }
[Fact] public void TestZeroAndNegativeZeroPair() { var data = new List<int> { 0, 0 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Empty(result); }
[Fact] public void TestMultiplePairsWithSameAbsoluteValue() { var data = new List<int> { 3, -3, 3, -3 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(2, result.Count); Assert.Equal(-3, result[0]); Assert.Equal(3, result[1]); }
[Fact] public void TestLargeAbsoluteValues() { var data = new List<int> { 1000, -1000, 500, -500 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(4, result.Count); Assert.Equal(-500, result[0]); Assert.Equal(500, result[1]); Assert.Equal(-1000, result[2]); Assert.Equal(1000, result[3]); }
[Fact] public void TestPairAtEndOfList() { var data = new List<int> { 1, 2, 3, -3 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(2, result.Count); Assert.Equal(-3, result[0]); Assert.Equal(3, result[1]); }
[Fact] public void TestThreePairsInReverseOrder() { var data = new List<int> { -7, 7, -4, 4, -1, 1 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(6, result.Count); Assert.Equal(-1, result[0]); Assert.Equal(1, result[1]); Assert.Equal(-4, result[2]); Assert.Equal(4, result[3]); Assert.Equal(-7, result[4]); Assert.Equal(7, result[5]); }

    }
}
