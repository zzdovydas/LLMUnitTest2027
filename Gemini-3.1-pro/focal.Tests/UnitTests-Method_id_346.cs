using Xunit;

namespace focal.Tests
{
    public class Method_id_346Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GetMinimalNextCoinContainsZeroReturnsZero() { var exchanges = new Dictionary<int, int[]> { { 5, new int[] { 3, 0, 2 } } }; var result = Method_id_346.GetMinimalNextCoin(5, exchanges); Assert.Equal(0, result); }
[Fact] public void GetMinimalNextCoinNormalReturnsNextCoinWithMinimalChange() { var exchanges = new Dictionary<int, int[]> { { 10, new int[] { 4, 6, 8 } }, { 4, new int[] { 2, 3 } }, { 6, new int[] { 1, 5 } }, { 8, new int[] { 3, 4 } } }; var result = Method_id_346.GetMinimalNextCoin(10, exchanges); Assert.Equal(6, result); }
[Fact] public void GetMinimalNextCoinEmptyChangesReturnsMaxValue() { var exchanges = new Dictionary<int, int[]> { { 7, new int[0] } }; var result = Method_id_346.GetMinimalNextCoin(7, exchanges); Assert.Equal(int.MaxValue, result); }
[Fact] public void GetMinimalNextCoinTiesReturnsFirstNextCoin() { var exchanges = new Dictionary<int, int[]> { { 10, new int[] { 4, 6, 8 } }, { 4, new int[] { 2, 3 } }, { 6, new int[] { 1, 5 } }, { 8, new int[] { 1, 4 } } }; var result = Method_id_346.GetMinimalNextCoin(10, exchanges); Assert.Equal(6, result); }

    }
}
