using Xunit;

namespace focal.Tests
{
    public class Method_id_315Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNegativeNumberThrowsArgumentException() { var number = -1; var exception = Assert.Throws<ArgumentException>(() => Method_id_315.IsKeithNumber(number)); Assert.Equal("number cannot be negative", exception.Message); }
[Fact] public void TestZeroReturnsTrue() { var number = 0; var result = Method_id_315.IsKeithNumber(number); Assert.True(result); }
[Fact] public void TestNonKeithNumberReturnsFalse() { var number = 10; var result = Method_id_315.IsKeithNumber(number); Assert.False(result); }
[Fact] public void TestKeithNumberReturnsTrue() { var number = 14; var result = Method_id_315.IsKeithNumber(number); Assert.True(result); }
[Fact] public void TestSingleDigitNumberThrowsIndexOutOfRangeException() { var number = 1; var exception = Assert.Throws<IndexOutOfRangeException>(() => Method_id_315.IsKeithNumber(number)); Assert.NotNull(exception); }

    }
}
