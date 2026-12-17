using Xunit;

namespace focal.Tests
{
    public class Method_id_500Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsZero() { int[] array = new int[0]; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(0, result); }
[Fact] public void TestSingleElementArrayReturnsOne() { int[] array = new int[] { 7 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(1, result); }
[Fact] public void TestMultipleDistinctHeightsReturnsCorrectCount() { int[] array = new int[] { 1, 3, 2, 3, 4 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(1, result); }
[Fact] public void TestMultipleHighestCandlesReturnsCountOfHighest() { int[] array = new int[] { 2, 4, 4, 1, 4 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(3, result); }
[Fact] public void TestAllElementsSameReturnsArrayLength() { int[] array = new int[] { 5, 5, 5, 5 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(4, result); }

    }
}
