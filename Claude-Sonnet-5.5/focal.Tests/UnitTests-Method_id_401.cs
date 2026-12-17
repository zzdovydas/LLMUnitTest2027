using Xunit;

namespace focal.Tests
{
    public class Method_id_401Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyListReturnsEmptyList() { var data = new List<int>(); var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Empty(result); }
[Fact] public void TestPositiveFirstPairReturnsNegativeThenPositive() { var data = new List<int> { 1, -1 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(new List<int> { -1, 1 }, result); }
[Fact] public void TestNegativeFirstPairReturnsNegativeThenPositive() { var data = new List<int> { -1, 1 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(new List<int> { -1, 1 }, result); }
[Fact] public void TestNoMatchingPairsReturnsEmptyList() { var data = new List<int> { 1, 2, 3 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Empty(result); }
[Fact] public void TestLargerPairFirstInsertsSmallerPairBeforeIt() { var data = new List<int> { 2, -2, 1, -1 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(new List<int> { -1, 1, -2, 2 }, result); }
[Fact] public void TestSmallerPairFirstAppendsLargerPairAtEnd() { var data = new List<int> { 1, -1, 2, -2 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(new List<int> { -1, 1, -2, 2 }, result); }
[Fact] public void TestUnmatchedElementsAreIgnored() { var data = new List<int> { 1, 2, -1, 3 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(new List<int> { -1, 1 }, result); }
[Fact] public void TestDuplicatePairsAreBothPlaced() { var data = new List<int> { 1, 1, -1, -1 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(new List<int> { -1, 1, -1, 1 }, result); }
[Fact] public void TestNegativeFirstLargerPairBeforeSmallerPair() { var data = new List<int> { -2, 2, -1, 1 }; var result = Method_id_401.OrderByAbsoluteOrder(data); Assert.Equal(new List<int> { -1, 1, -2, 2 }, result); }

    }
}
