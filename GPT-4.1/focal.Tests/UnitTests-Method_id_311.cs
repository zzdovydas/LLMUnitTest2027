using Xunit;

namespace focal.Tests
{
    public class Method_id_311Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CalculateAliquotSumNegativeNumberThrowsArgumentException() { Assert.Throws<ArgumentException>(() => Method_id_311.CalculateAliquotSum(-1)); }
[Fact] public void CalculateAliquotSumZeroReturnsZero() { var result = Method_id_311.CalculateAliquotSum(0); Assert.Equal(0, result); }
[Fact] public void CalculateAliquotSumOneReturnsZero() { var result = Method_id_311.CalculateAliquotSum(1); Assert.Equal(0, result); }
[Fact] public void CalculateAliquotSumPrimeNumberReturnsOne() { var result = Method_id_311.CalculateAliquotSum(13); Assert.Equal(1, result); }
[Fact] public void CalculateAliquotSumPerfectNumberReturnsItselfExcludingLast() { var result = Method_id_311.CalculateAliquotSum(28); Assert.Equal(28, result); }
[Fact] public void CalculateAliquotSumCompositeReturnsSumOfDivisorsExcludingItself() { var result = Method_id_311.CalculateAliquotSum(12); Assert.Equal(16, result); }

    }
}
