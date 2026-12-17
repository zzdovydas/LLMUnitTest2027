using Xunit;

namespace focal.Tests
{
    public class Method_id_463Tests
    {
        // Generated tests will be inserted below.
        [Theory]
[InlineData(int.MinValue)]
[InlineData(-1)]
[InlineData(0)]
[InlineData(1)]
void TestNumbersLessThanTwoReturnFalse(int number)
{
    int input = number;
    bool actual = Method_id_463.CheckNumber(input);
    Assert.False(actual);
}
[Fact]
void TestSmallestPrimeReturnsTrue()
{
    int input = 2;
    bool actual = Method_id_463.CheckNumber(input);
    Assert.True(actual);
}
[Theory]
[InlineData(3)]
[InlineData(5)]
[InlineData(97)]
[InlineData(int.MaxValue)]
void TestPrimeNumbersReturnTrue(int number)
{
    int input = number;
    bool actual = Method_id_463.CheckNumber(input);
    Assert.True(actual);
}
[Theory]
[InlineData(4)]
[InlineData(6)]
void TestCompositeNumbersWithFirstDivisorReturnFalse(int number)
{
    int input = number;
    bool actual = Method_id_463.CheckNumber(input);
    Assert.False(actual);
}
[Theory]
[InlineData(9)]
[InlineData(15)]
[InlineData(25)]
[InlineData(49)]
void TestCompositeNumbersWithLaterDivisorReturnFalse(int number)
{
    int input = number;
    bool actual = Method_id_463.CheckNumber(input);
    Assert.False(actual);
}

    }
}
