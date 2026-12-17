using Xunit;

namespace focal.Tests
{
    public class Method_id_500Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsZero() { var array = new int[0]; var result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(0, result); }
[Fact] public void TestSingleElementArrayReturnsOne() { var array = new[] { 7 }; var result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(1, result); }
[Fact] public void TestMultipleElementsWithUniqueHighestReturnsOne() { var array = new[] { 2, 5, 3, 1 }; var result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(1, result); }
[Fact] public void TestMultipleElementsWithRepeatedHighestReturnsItsFrequency() { var array = new[] { 4, 1, 4, 2, 4, 3 }; var result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(3, result); }
[Fact] public void TestMultipleNegativeElementsCountsHighestValue() { var array = new[] { -5, -2, -2, -8 }; var result = Method_id_500.NumberHigestBirthdayCandles(array); Assert.Equal(2, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { int[] array = null; Assert.Throws<NullReferenceException>(() => Method_id_500.NumberHigestBirthdayCandles(array)); }

    }
}
