using Xunit;

namespace focal.Tests
{
    public class Method_id_311Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CalculateAliquotSumThrowsArgumentExceptionForNegativeNumber() { var number = -1; var exception = Assert.Throws<ArgumentException>(() => Method_id_311.CalculateAliquotSum(number)); Assert.Equal("number cannot be negative", exception.Message); }
[Fact] public void CalculateAliquotSumReturnsZeroForZero() { var number = 0; var result = Method_id_311.CalculateAliquotSum(number); Assert.Equal(0, result); }
[Fact] public void CalculateAliquotSumReturnsZeroForOne() { var number = 1; var result = Method_id_311.CalculateAliquotSum(number); Assert.Equal(0, result); }
[Fact] public void CalculateAliquotSumReturnsOneForTwo() { var number = 2; var result = Method_id_311.CalculateAliquotSum(number); Assert.Equal(1, result); }
[Fact] public void CalculateAliquotSumReturnsOneForPrimeNumber() { var number = 5; var result = Method_id_311.CalculateAliquotSum(number); Assert.Equal(1, result); }
[Fact] public void CalculateAliquotSumReturnsProperDivisorSumForCompositeNumber() { var number = 8; var result = Method_id_311.CalculateAliquotSum(number); Assert.Equal(7, result); }

    }
}
