using Xunit;

namespace focal.Tests
{
    public class Method_id_346Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GetMinimalNextCoinReturnsZeroWhenChangeIsZero() { var exchanges = new Dictionary<int, int[]> { { 6, new int[] { 0, 3, 5 } } }; var result = Method_id_346.GetMinimalNextCoin(6, exchanges); Assert.Equal(0, result); }
[Fact] public void GetMinimalNextCoinReturnsNextCoinWithMinimalChange() { var exchanges = new Dictionary<int, int[]> { { 6, new int[] { 3, 4 } }, { 3, new int[] { 4, 1 } }, { 4, new int[] { 2, 5 } }, { 1, new int[] { 10, 8 } }, { 2, new int[] { 5 } }, { 5, new int[] { 6 } }, { 10, new int[] { 0 } }, { 8, new int[] { 0 } } }; var result = Method_id_346.GetMinimalNextCoin(6, exchanges); Assert.Equal(3, result); }
[Fact] public void GetMinimalNextCoinReturnsIntMaxValueWhenNoChanges() { var exchanges = new Dictionary<int, int[]> { { 7, new int[0] } }; var result = Method_id_346.GetMinimalNextCoin(7, exchanges); Assert.Equal(int.MaxValue, result); }
[Fact] public void GetMinimalNextCoinRespectsMinimalChangeAmongMultipleOptions() { var exchanges = new Dictionary<int, int[]> { { 9, new int[] { 5, 8 } }, { 5, new int[] { 7, 2 } }, { 8, new int[] { 1, 3 } }, { 7, new int[] { 4 } }, { 2, new int[] { 9 } }, { 1, new int[] { 2 } }, { 3, new int[] { 0 } }, { 4, new int[] { 12 } }, { 9, new int[] { 5, 8 } }, { 12, new int[] { 20 } }, { 20, new int[] { 0 } } }; var result = Method_id_346.GetMinimalNextCoin(9, exchanges); Assert.Equal(8, result); }

    }
}
