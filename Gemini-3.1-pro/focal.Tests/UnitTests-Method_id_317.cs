using Xunit;

namespace focal.Tests
{
    public class Method_id_317Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroReturnsTrue() { int number = 0; bool result = Method_id_317.IsNarcissistic(number); Assert.True(result); }
[Theory] [InlineData(1)] [InlineData(153)] [InlineData(370)] [InlineData(371)] [InlineData(407)] [InlineData(1634)] public void TestNarcissisticNumbersReturnTrue(int number) { bool result = Method_id_317.IsNarcissistic(number); Assert.True(result); }
[Theory] [InlineData(10)] [InlineData(154)] [InlineData(300)] [InlineData(1635)] public void TestNonNarcissisticNumbersReturnFalse(int number) { bool result = Method_id_317.IsNarcissistic(number); Assert.False(result); }
[Theory] [InlineData(-153)] [InlineData(-1)] public void TestNegativeNumbersReturnFalse(int number) { bool result = Method_id_317.IsNarcissistic(number); Assert.False(result); }

    }
}
