using Xunit;

namespace focal.Tests
{
    public class Method_id_346Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GetMinimalNextCoinReturnsZeroWhenChangeIsZeroDirectly() { var exchanges = new Dictionary<int, int[]> { { 6, new int[] { 0 } } }; Assert.Equal(0, Method_id_346.GetMinimalNextCoin(6, exchanges)); }
[Fact] public void GetMinimalNextCoinReturnsZeroWhenZeroChangeFoundLater() { var exchanges = new Dictionary<int, int[]> { { 6, new int[] { 1, 3, 0 } }, { 1, new int[] { 10 } }, { 3, new int[] { 5 } } }; Assert.Equal(0, Method_id_346.GetMinimalNextCoin(6, exchanges)); }
[Fact] public void GetMinimalNextCoinFindsMinimalNextCoinCorrectly() { var exchanges = new Dictionary<int, int[]> { { 10, new int[] { 1, 2, 3 } }, { 1, new int[] { 5, 6 } }, { 2, new int[] { 2, 8 } }, { 3, new int[] { 4, 7 } } }; Assert.Equal(2, Method_id_346.GetMinimalNextCoin(10, exchanges)); }
[Fact] public void GetMinimalNextCoinHandlesMultipleCandidatesWithSameMinimalChange() { var exchanges = new Dictionary<int, int[]> { { 10, new int[] { 1, 2, 3 } }, { 1, new int[] { 5 } }, { 2, new int[] { 5 } }, { 3, new int[] { 6 } } }; Assert.Equal(1, Method_id_346.GetMinimalNextCoin(10, exchanges)); }
[Fact] public void GetMinimalNextCoinReturnsMaxValueWhenCoinChangesIsEmpty() { var exchanges = new Dictionary<int, int[]> { { 7, new int[] { } } }; Assert.Equal(int.MaxValue, Method_id_346.GetMinimalNextCoin(7, exchanges)); }
[Fact] public void GetMinimalNextCoinThrowsKeyNotFoundExceptionWhenCoinDoesNotExist() { var exchanges = new Dictionary<int, int[]> { { 1, new int[] { 10 } } }; Assert.Throws<KeyNotFoundException>(() => Method_id_346.GetMinimalNextCoin(99, exchanges)); }
[Fact] public void GetMinimalNextCoinThrowsKeyNotFoundExceptionWhenChangeDoesNotExist() { var exchanges = new Dictionary<int, int[]> { { 10, new int[] { 1, 99 } }, { 1, new int[] { 5 } } }; Assert.Throws<KeyNotFoundException>(() => Method_id_346.GetMinimalNextCoin(10, exchanges)); }
[Fact] public void GetMinimalNextCoinThrowsInvalidOperationExceptionWhenCurrentChangeIsEmpty() { var exchanges = new Dictionary<int, int[]> { { 8, new int[] { 1 } }, { 1, new int[] { } } }; Assert.Throws<InvalidOperationException>(() => Method_id_346.GetMinimalNextCoin(8, exchanges)); }
[Fact] public void GetMinimalNextCoinHandlesNegativeChangeValues() { var exchanges = new Dictionary<int, int[]> { { 10, new int[] { 1, 2 } }, { 1, new int[] { -5 } }, { 2, new int[] { -2 } } }; Assert.Equal(1, Method_id_346.GetMinimalNextCoin(10, exchanges)); }
[Fact] public void GetMinimalNextCoinHandlesLargeIntegerValues() { var exchanges = new Dictionary<int, int[]> { { 1000, new int[] { 100, 200 } }, { 100, new int[] { 1000000 } }, { 200, new int[] { 999999 } } }; Assert.Equal(200, Method_id_346.GetMinimalNextCoin(1000, exchanges)); }

    }
}
