using Xunit;

namespace focal.Tests
{
    public class Method_id_500Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsZero() { int[] array = new int[0]; int expected = 0; int actual = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(expected, actual); }
[Fact] public void TestSingleElementArrayReturnsOne() { int[] array = new int[] { 10 }; int expected = 1; int actual = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(expected, actual); }
[Fact] public void TestHighestCandleAppearsOnce() { int[] array = new int[] { 1, 2, 3, 5, 4 }; int expected = 1; int actual = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(expected, actual); }
[Fact] public void TestHighestCandleAppearsMultipleTimes() { int[] array = new int[] { 1, 4, 2, 4, 3 }; int expected = 2; int actual = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(expected, actual); }
[Fact] public void TestAllCandlesSameHeight() { int[] array = new int[] { 7, 7, 7, 7 }; int expected = 4; int actual = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(expected, actual); }
[Fact] public void TestMixedPositiveAndNegativeHighestIsPositive() { int[] array = new int[] { -5, -2, 1, 3, 2, 3 }; int expected = 2; int actual = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(expected, actual); }
[Fact] public void TestAllNegativeNumbersHighestIsNegative() { int[] array = new int[] { -5, -2, -7, -2 }; int expected = 2; int actual = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(expected, actual); }

    }
}
