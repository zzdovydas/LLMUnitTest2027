using Xunit;

namespace focal.Tests
{
    public class Method_id_311Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNegativeNumberThrowsArgumentException() { Assert.Throws<ArgumentException>(() => Method_id_311.CalculateAliquotSum(-1)); }
[Fact] public void TestZeroReturnsZero() { int result = Method_id_311.CalculateAliquotSum(0); Assert.Equal(0, result); }
[Fact] public void TestOneReturnsZero() { int result = Method_id_311.CalculateAliquotSum(1); Assert.Equal(0, result); }
[Theory] [InlineData(2, 1)] [InlineData(6, 6)] [InlineData(12, 16)] [InlineData(28, 28)] [InlineData(13, 1)] public void TestPositiveNumbersReturnExpectedAliquotSum(int number, int expected) { int result = Method_id_311.CalculateAliquotSum(number); Assert.Equal(expected, result); }
[Fact] public void TestNegativeNumberExceptionMessage() { var ex = Assert.Throws<ArgumentException>(() => Method_id_311.CalculateAliquotSum(-5)); Assert.Contains("number cannot be negative", ex.Message); }

    }
}
