using Xunit;

namespace focal.Tests
{
    public class Method_id_317Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestZeroIsNarcissistic()
{
    var number = 0;
    var result = Method_id_317.IsNarcissistic(number);
    Assert.True(result);
}
[Fact]
void TestSingleDigitIsNarcissistic()
{
    var number = 7;
    var result = Method_id_317.IsNarcissistic(number);
    Assert.True(result);
}
[Fact]
void TestKnownNarcissisticNumberIsNarcissistic()
{
    var number = 153;
    var result = Method_id_317.IsNarcissistic(number);
    Assert.True(result);
}
[Fact]
void TestNonNarcissisticNumberReturnsFalse()
{
    var number = 10;
    var result = Method_id_317.IsNarcissistic(number);
    Assert.False(result);
}
[Fact]
void TestNegativeNumberReturnsFalse()
{
    var number = -153;
    var result = Method_id_317.IsNarcissistic(number);
    Assert.False(result);
}
[Fact]
void TestMinimumIntValueReturnsFalse()
{
    var number = int.MinValue;
    var result = Method_id_317.IsNarcissistic(number);
    Assert.False(result);
}
[Fact]
void TestMaximumIntValueReturnsFalse()
{
    var number = int.MaxValue;
    var result = Method_id_317.IsNarcissistic(number);
    Assert.False(result);
}

    }
}
