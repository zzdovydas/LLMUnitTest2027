using Xunit;

namespace focal.Tests
{
    public class Method_id_401Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyListReturnsEmptyList() { var input = new List<int>(); var result = Method_id_401.OrderByAbsoluteOrder(input); Assert.Empty(result); }
[Fact] public void TestNoPairsReturnsEmptyList() { var input = new List<int>{ 1, 2, 3 }; var result = Method_id_401.OrderByAbsoluteOrder(input); Assert.Empty(result); }
[Fact] public void TestSinglePairReturnsInOrderAbsolute() { var input = new List<int>{ 3, -3 }; var result = Method_id_401.OrderByAbsoluteOrder(input); Assert.Equal(new List<int>{ -3, 3 }, result); }
[Fact] public void TestMultiplePairsUnorderedInputReturnsOrderedByAbsoluteValue() { var input = new List<int>{ -4, 2, 4, -2 }; var result = Method_id_401.OrderByAbsoluteOrder(input); Assert.Equal(new List<int>{ -2, 2, -4, 4 }, result); }
[Fact] public void TestMultiplePairsMixedOrderInput() { var input = new List<int>{ 5, -3, 3, -5 }; var result = Method_id_401.OrderByAbsoluteOrder(input); Assert.Equal(new List<int>{ -3, 3, -5, 5 }, result); }
[Fact] public void TestPairWithZeroIncludedIgnoresZero() { var input = new List<int>{ 0, 1, -1 }; var result = Method_id_401.OrderByAbsoluteOrder(input); Assert.Equal(new List<int>{ -1, 1 }, result); }
[Fact] public void TestAllNegativesAndPositivesIncluded() { var input = new List<int>{ 8, -8, 7, -7, 2, -2, 1, -1 }; var result = Method_id_401.OrderByAbsoluteOrder(input); Assert.Equal(new List<int>{ -1, 1, -2, 2, -7, 7, -8, 8 }, result); }
[Fact] public void TestMultiplePairsAndUnpairedNumbersIgnoresUnpaireds() { var input = new List<int>{ 4, -4, 10, 100, -100, 15, -10 }; var result = Method_id_401.OrderByAbsoluteOrder(input); Assert.Equal(new List<int>{ -4, 4, -10, 10, -100, 100 }, result); }
[Fact] public void TestDuplicatesHandlesMultipleSamePairs() { var input = new List<int>{ 1, -1, 1, -1 }; var result = Method_id_401.OrderByAbsoluteOrder(input); Assert.Equal(new List<int>{ -1, 1, -1, 1 }, result); }

    }
}
