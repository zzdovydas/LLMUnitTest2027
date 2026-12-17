using Xunit;

namespace focal.Tests
{
    public class Method_id_346Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestChangeContainsZeroReturnsZero() { var exchanges = new Dictionary<int, int[]> { { 3, new int[] { 0 } } }; var result = Method_id_346.GetMinimalNextCoin(3, exchanges); Assert.Equal(0, result); }
[Fact] public void TestLaterChangeHasLesserMinimumReturnsThatChange() { var exchanges = new Dictionary<int, int[]> { { 6, new int[] { 5, 3 } }, { 5, new int[] { 2, 4 } }, { 3, new int[] { 0 } } }; var result = Method_id_346.GetMinimalNextCoin(6, exchanges); Assert.Equal(3, result); }
[Fact] public void TestLaterChangeHasGreaterMinimumKeepsFirstChange() { var exchanges = new Dictionary<int, int[]> { { 6, new int[] { 3, 5 } }, { 3, new int[] { 1 } }, { 5, new int[] { 2 } } }; var result = Method_id_346.GetMinimalNextCoin(6, exchanges); Assert.Equal(3, result); }
[Fact] public void TestEqualMinimumsKeepsFirstChange() { var exchanges = new Dictionary<int, int[]> { { 6, new int[] { 4, 5 } }, { 4, new int[] { 2, 3 } }, { 5, new int[] { 2, 7 } } }; var result = Method_id_346.GetMinimalNextCoin(6, exchanges); Assert.Equal(4, result); }
[Fact] public void TestEmptyChangesReturnsIntMaxValue() { var exchanges = new Dictionary<int, int[]> { { 6, new int[0] } }; var result = Method_id_346.GetMinimalNextCoin(6, exchanges); Assert.Equal(int.MaxValue, result); }
[Fact] public void TestMissingCoinKeyThrowsKeyNotFoundException() { var exchanges = new Dictionary<int, int[]>(); Assert.Throws<KeyNotFoundException>(() => Method_id_346.GetMinimalNextCoin(6, exchanges)); }
[Fact] public void TestMissingChangeKeyThrowsKeyNotFoundException() { var exchanges = new Dictionary<int, int[]> { { 6, new int[] { 3 } } }; Assert.Throws<KeyNotFoundException>(() => Method_id_346.GetMinimalNextCoin(6, exchanges)); }
[Fact] public void TestEmptyChangeArrayOfNextCoinThrowsInvalidOperationException() { var exchanges = new Dictionary<int, int[]> { { 6, new int[] { 3 } }, { 3, new int[0] } }; Assert.Throws<InvalidOperationException>(() => Method_id_346.GetMinimalNextCoin(6, exchanges)); }

    }
}
