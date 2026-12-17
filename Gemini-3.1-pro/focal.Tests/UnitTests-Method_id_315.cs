using Xunit;

namespace focal.Tests
{
    public class Method_id_315Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNegativeNumberThrowsArgumentException() { Assert.Throws<ArgumentException>(() => Method_id_315.IsKeithNumber(-1)); }
[Theory] [InlineData(14)] [InlineData(19)] [InlineData(28)] [InlineData(47)] [InlineData(197)] public void TestValidKeithNumbersReturnTrue(int number) { Assert.True(Method_id_315.IsKeithNumber(number)); }
[Theory] [InlineData(10)] [InlineData(12)] [InlineData(100)] [InlineData(200)] public void TestNonKeithNumbersReturnFalse(int number) { Assert.False(Method_id_315.IsKeithNumber(number)); }
[Fact] public void TestZeroThrowsIndexOutOfRangeException() { Assert.Throws<IndexOutOfRangeException>(() => Method_id_315.IsKeithNumber(0)); }
[Fact] public void TestOneThrowsIndexOutOfRangeException() { Assert.Throws<IndexOutOfRangeException>(() => Method_id_315.IsKeithNumber(1)); }
[Fact] public void TestSingleDigitTwoReturnsTrue() { Assert.True(Method_id_315.IsKeithNumber(2)); }

    }
}
