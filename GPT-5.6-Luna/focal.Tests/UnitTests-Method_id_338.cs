using Xunit;

namespace focal.Tests
{
    public class Method_id_338Tests
    {
        // Generated tests will be inserted below.
        [Theory]
[InlineData(-1)]
[InlineData(0)]
[InlineData(1)]
void IsPrimeReturnsTrueWhenNoChecksAreRequested(int timesToCheck)
{
    var numberToTest = 0;
    var result = Method_id_338.IsPrime(numberToTest, timesToCheck);
    Assert.True(result);
}
[Theory]
[InlineData(2)]
[InlineData(3)]
[InlineData(7)]
void IsPrimeReturnsTrueForPrimeNumbers(int numberToTest)
{
    var timesToCheck = 3;
    var result = Method_id_338.IsPrime(numberToTest, timesToCheck);
    Assert.True(result);
}
[Fact]
void IsPrimeReturnsFalseWhenAProbablePrimeCheckFails()
{
    var numberToTest = 4;
    var timesToCheck = 3;
    var result = Method_id_338.IsPrime(numberToTest, timesToCheck);
    Assert.False(result);
}
[Fact]
void IsPrimeReturnsFalseForOneWhenChecksAreRequested()
{
    var numberToTest = 1;
    var timesToCheck = 2;
    var result = Method_id_338.IsPrime(numberToTest, timesToCheck);
    Assert.False(result);
}
[Theory]
[InlineData(0)]
[InlineData(-1)]
void IsPrimeThrowsWhenTheRandomRangeIsInvalid(int numberToTest)
{
    var timesToCheck = 2;
    var exception = Assert.Throws<System.ArgumentOutOfRangeException>(() => Method_id_338.IsPrime(numberToTest, timesToCheck));
    Assert.NotNull(exception);
}

    }
}
