using Xunit;

namespace focal.Tests
{
    public class Method_id_500Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayReturnsZero() { int[] array = new int[0]; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(0, result); }
[Fact] internal void TestSingleElementArrayReturnsOne() { int[] array = new int[] { 5 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(1, result); }
[Fact] internal void TestAllSameElementsReturnsArrayLength() { int[] array = new int[] { 3, 3, 3, 3 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(4, result); }
[Fact] internal void TestOneMaximumElementReturnsOne() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(1, result); }
[Fact] internal void TestMultipleMaximumElementsReturnsCorrectCount() { int[] array = new int[] { 3, 2, 1, 3 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(2, result); }
[Fact] internal void TestMultipleMaximumElementsAtEndReturnsCorrectCount() { int[] array = new int[] { 1, 2, 4, 4, 4 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(3, result); }
[Fact] internal void TestMultipleMaximumElementsAtStartReturnsCorrectCount() { int[] array = new int[] { 5, 5, 5, 3, 2, 1 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(3, result); }
[Fact] internal void TestTwoElementsWithSameValueReturnsTwo() { int[] array = new int[] { 7, 7 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(2, result); }
[Fact] internal void TestTwoElementsWithDifferentValuesReturnsOne() { int[] array = new int[] { 3, 5 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(1, result); }
[Fact] internal void TestLargeArrayWithOneMaximumReturnsOne() { int[] array = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(1, result); }
[Fact] internal void TestMixedValuesWithMultipleMaximumsReturnsCorrectCount() { int[] array = new int[] { 4, 3, 2, 1, 2, 3, 4 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(2, result); }

    }
}
