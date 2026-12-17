using Xunit;

namespace focal.Tests
{
    public class Method_id_315Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNegativeNumberThrowsArgumentException() { var number = -1; Assert.Throws<ArgumentException>(() => Method_id_315.IsKeithNumber(number)); }
[Fact] public void TestZeroThrowsIndexOutOfRangeException() { var number = 0; Assert.Throws<IndexOutOfRangeException>(() => Method_id_315.IsKeithNumber(number)); }
[Fact] public void TestOneThrowsIndexOutOfRangeException() { var number = 1; Assert.Throws<IndexOutOfRangeException>(() => Method_id_315.IsKeithNumber(number)); }
[Theory] [InlineData(2)] [InlineData(7)] [InlineData(9)] [InlineData(14)] [InlineData(19)] [InlineData(28)] [InlineData(47)] [InlineData(61)] [InlineData(75)] [InlineData(197)] [InlineData(742)] public void TestKeithNumbersReturnTrue(int number) { var result = Method_id_315.IsKeithNumber(number); Assert.True(result); }
[Theory] [InlineData(10)] [InlineData(12)] [InlineData(15)] [InlineData(100)] [InlineData(198)] public void TestNonKeithNumbersReturnFalse(int number) { var result = Method_id_315.IsKeithNumber(number); Assert.False(result); }

    }
}
