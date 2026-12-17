using Xunit;

namespace focal.Tests
{
    public class Method_id_311Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CalculateAliquotSumNegativeNumberThrowsArgumentException() { int number = -1; Assert.Throws<ArgumentException>(() => Method_id_311.CalculateAliquotSum(number)); }
[Theory] [InlineData(0, 0)] [InlineData(1, 0)] [InlineData(2, 1)] [InlineData(6, 6)] [InlineData(7, 1)] [InlineData(15, 9)] public void CalculateAliquotSumValidNumbersReturnsExpectedSum(int number, int expected) { int actual = Method_id_311.CalculateAliquotSum(number); Assert.Equal(expected, actual); }

    }
}
