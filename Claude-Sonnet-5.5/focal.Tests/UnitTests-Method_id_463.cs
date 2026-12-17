using Xunit;

namespace focal.Tests
{
    public class Method_id_463Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(-5)] [InlineData(0)] [InlineData(1)] public void TestNumberLessThanTwoReturnsFalse(int number) { bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Theory] [InlineData(2)] [InlineData(3)] [InlineData(5)] [InlineData(13)] [InlineData(97)] [InlineData(7919)] public void TestPrimeNumbersReturnTrue(int number) { bool result = Method_id_463.CheckNumber(number); Assert.True(result); }
[Theory] [InlineData(4)] [InlineData(6)] [InlineData(9)] [InlineData(15)] [InlineData(25)] [InlineData(100)] public void TestCompositeNumbersReturnFalse(int number) { bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] public void TestLargePrimeReturnsTrue() { int number = 2147483647; bool result = Method_id_463.CheckNumber(number); Assert.True(result); }

    }
}
