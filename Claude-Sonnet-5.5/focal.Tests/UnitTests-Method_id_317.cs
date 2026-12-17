using Xunit;

namespace focal.Tests
{
    public class Method_id_317Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(153)] [InlineData(370)] [InlineData(371)] [InlineData(407)] [InlineData(1634)] [InlineData(9474)] public void TestNarcissisticNumbersReturnTrue(int number) { var result = Method_id_317.IsNarcissistic(number); Assert.True(result); }
[Theory] [InlineData(10)] [InlineData(100)] [InlineData(152)] [InlineData(154)] [InlineData(9475)] public void TestNonNarcissisticNumbersReturnFalse(int number) { var result = Method_id_317.IsNarcissistic(number); Assert.False(result); }
[Theory] [InlineData(1)] [InlineData(5)] [InlineData(9)] public void TestSingleDigitNumbersReturnTrue(int number) { var result = Method_id_317.IsNarcissistic(number); Assert.True(result); }
[Fact] public void TestZeroReturnsTrue() { var result = Method_id_317.IsNarcissistic(0); Assert.True(result); }
[Theory] [InlineData(-1)] [InlineData(-153)] public void TestNegativeNumbersReturnFalse(int number) { var result = Method_id_317.IsNarcissistic(number); Assert.False(result); }

    }
}
