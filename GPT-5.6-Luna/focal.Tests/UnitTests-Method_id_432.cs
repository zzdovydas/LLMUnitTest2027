using Xunit;

namespace focal.Tests
{
    public class Method_id_432Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNoRangesReturnsZero() { int[,] ranges = new int[0, 3]; int actual = Method_id_432.GetHighestValueFromArray(4, 0, ranges); Assert.Equal(0, actual); }
[Fact] void TestSingleElementWithEmptyRangeReturnsZero() { int[,] ranges = new int[,] { { 1, 1, 10 } }; int actual = Method_id_432.GetHighestValueFromArray(1, 1, ranges); Assert.Equal(0, actual); }
[Fact] void TestFullRangeAddsValueToEveryElement() { int[,] ranges = new int[,] { { 1, 5, 3 } }; int actual = Method_id_432.GetHighestValueFromArray(4, 1, ranges); Assert.Equal(3, actual); }
[Fact] void TestOverlappingAndNegativeUpdatesReturnHighestValue() { int[,] ranges = new int[,] { { 2, 4, 5 }, { 1, 5, -1 } }; int actual = Method_id_432.GetHighestValueFromArray(5, 2, ranges); Assert.Equal(4, actual); }
[Fact] void TestZeroIncrementLeavesMaximumUnchanged() { int[,] ranges = new int[,] { { 1, 4, 0 } }; int actual = Method_id_432.GetHighestValueFromArray(3, 1, ranges); Assert.Equal(0, actual); }
[Fact] void TestHighestValueAtLastPositionIsReturned() { int[,] ranges = new int[,] { { 3, 4, 9 } }; int actual = Method_id_432.GetHighestValueFromArray(3, 1, ranges); Assert.Equal(9, actual); }
[Fact] void TestZeroLengthArrayThrowsIndexOutOfRangeException() { int[,] ranges = new int[0, 3]; System.IndexOutOfRangeException exception = Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_432.GetHighestValueFromArray(0, 0, ranges)); Assert.NotNull(exception); }

    }
}
