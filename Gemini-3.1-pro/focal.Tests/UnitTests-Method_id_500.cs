using Xunit;

namespace focal.Tests
{
    public class Method_id_500Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsZero() { int[] input = new int[0]; int result = Method_id_500.NumberHigestBirthdayCandles(input); Assert.Equal(0, result); }
[Fact] public void TestSingleElementReturnsOne() { int[] input = new int[] { 42 }; int result = Method_id_500.NumberHigestBirthdayCandles(input); Assert.Equal(1, result); }
[Fact] public void TestMultipleElementsSingleMaxReturnsOne() { int[] input = new int[] { 1, 5, 3, 2 }; int result = Method_id_500.NumberHigestBirthdayCandles(input); Assert.Equal(1, result); }
[Fact] public void TestMultipleElementsMultipleMaxReturnsCount() { int[] input = new int[] { 4, 4, 1, 3, 4 }; int result = Method_id_500.NumberHigestBirthdayCandles(input); Assert.Equal(3, result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { int[] input = null; Assert.Throws<NullReferenceException>(() => Method_id_500.NumberHigestBirthdayCandles(input)); }

    }
}
