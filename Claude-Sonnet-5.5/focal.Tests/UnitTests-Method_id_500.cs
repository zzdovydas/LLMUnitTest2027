using Xunit;

namespace focal.Tests
{
    public class Method_id_500Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsZero() { int[] array = new int[0]; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(0, result); }
[Fact] public void TestSingleElementArrayReturnsOne() { int[] array = new int[] { 5 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(1, result); }
[Fact] public void TestMultipleElementsWithSingleMaxReturnsOne() { int[] array = new int[] { 1, 2, 3, 4 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(1, result); }
[Fact] public void TestMultipleElementsWithMultipleMaxReturnsCount() { int[] array = new int[] { 3, 2, 1, 3 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(2, result); }
[Fact] public void TestAllElementsEqualReturnsLength() { int[] array = new int[] { 4, 4, 4, 4, 4 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(5, result); }
[Fact] public void TestNegativeNumbersReturnsCountOfHighest() { int[] array = new int[] { -3, -1, -1, -5 }; int result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(2, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_500.NumberHigestBirthdayCandles(null)); }

    }
}
