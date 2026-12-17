using Xunit;

namespace focal.Tests
{
    public class Method_id_379Tests
    {
        // Generated tests will be inserted below.
        [Theory]
[InlineData(-1)]
[InlineData(0)]
[InlineData(1)]
void IsPrimeReturnsFalseForNumbersAtMostOne(int number)
{
    var result = Method_id_379.IsPrime(number);
    Assert.False(result);
}
[Theory]
[InlineData(2)]
[InlineData(3)]
void IsPrimeReturnsTrueForTwoAndThree(int number)
{
    var result = Method_id_379.IsPrime(number);
    Assert.True(result);
}
[Fact]
void IsPrimeReturnsFalseWhenNumberIsEven()
{
    var number = 4;
    var result = Method_id_379.IsPrime(number);
    Assert.False(result);
}
[Fact]
void IsPrimeReturnsFalseWhenOddNumberIsDivisibleByThree()
{
    var number = 9;
    var result = Method_id_379.IsPrime(number);
    Assert.False(result);
}
[Theory]
[InlineData(5)]
[InlineData(37)]
[InlineData(127)]
void IsPrimeReturnsTrueForPrimeNumbersThatPassDivisorChecks(int number)
{
    var result = Method_id_379.IsPrime(number);
    Assert.True(result);
}
[Fact]
void IsPrimeReturnsFalseWhenDivisibleByLoopDivisor()
{
    var number = 25;
    var result = Method_id_379.IsPrime(number);
    Assert.False(result);
}
[Theory]
[InlineData(49)]
[InlineData(143)]
void IsPrimeReturnsFalseWhenDivisibleByLoopOffsetDivisor(int number)
{
    var result = Method_id_379.IsPrime(number);
    Assert.False(result);
}
[Fact]
void IsPrimeReturnsFalseWhenDivisorIsFoundAfterMultipleLoopIterations()
{
    var number = 121;
    var result = Method_id_379.IsPrime(number);
    Assert.False(result);
}

    }
}
