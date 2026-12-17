using Xunit;

namespace focal.Tests
{
    public class Method_id_311Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNegativeNumberThrowsArgumentException() { var exception = Assert.Throws<ArgumentException>(() => Method_id_311.CalculateAliquotSum(-1)); Assert.Contains("cannot be negative", exception.Message); }
[Fact] internal void TestZeroReturnsZero() { int result = Method_id_311.CalculateAliquotSum(0); Assert.Equal(0, result); }
[Fact] internal void TestOneReturnsZero() { int result = Method_id_311.CalculateAliquotSum(1); Assert.Equal(0, result); }
[Fact] internal void TestTwoReturnsOne() { int result = Method_id_311.CalculateAliquotSum(2); Assert.Equal(1, result); }
[Fact] internal void TestPrimeNumberReturnsSumOfOne() { int result = Method_id_311.CalculateAliquotSum(7); Assert.Equal(1, result); }
[Fact] internal void TestPerfectNumberReturnsSumEqualToNumber() { int result = Method_id_311.CalculateAliquotSum(6); Assert.Equal(6, result); }
[Fact] internal void TestCompositeNumberReturnsCorrectSum() { int result = Method_id_311.CalculateAliquotSum(12); Assert.Equal(16, result); }
[Fact] internal void TestLargeNumberReturnsCorrectSum() { int result = Method_id_311.CalculateAliquotSum(100); Assert.Equal(117, result); }
[Theory] [InlineData(-5)] [InlineData(-100)] [InlineData(int.MinValue)] internal void TestNegativeNumbersThrowArgumentException(int number) { Assert.Throws<ArgumentException>(() => Method_id_311.CalculateAliquotSum(number)); }
[Theory] [InlineData(4, 3)] [InlineData(8, 7)] [InlineData(10, 8)] internal void TestVariousNumbersReturnCorrectSum(int number, int expectedSum) { int result = Method_id_311.CalculateAliquotSum(number); Assert.Equal(expectedSum, result); }

    }
}
