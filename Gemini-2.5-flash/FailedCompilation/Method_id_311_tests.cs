using Xunit;

namespace focal.Tests
{
    public class Method_id_311Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CalculateAliquotSumThrowsArgumentExceptionForNegativeNumber() { Arrange.Action act = () => Method_id_311.CalculateAliquotSum(-1); Assert.Throws<ArgumentException>(act); }
[Fact] public void CalculateAliquotSumReturnsZeroForZero() { Arrange.int number = 0; Act.int result = Method_id_311.CalculateAliquotSum(number); Assert.Equal(0, result); }
[Fact] public void CalculateAliquotSumReturnsZeroForOne() { Arrange.int number = 1; Act.int result = Method_id_311.CalculateAliquotSum(number); Assert.Equal(0, result); }
[Fact] public void CalculateAliquotSumReturnsOneForPrimeNumberSeven() { Arrange.int number = 7; Act.int result = Method_id_311.CalculateAliquotSum(number); Assert.Equal(1, result); }
[Fact] public void CalculateAliquotSumReturnsSixForPerfectNumberSix() { Arrange.int number = 6; Act.int result = Method_id_311.CalculateAliquotSum(number); Assert.Equal(6, result); }
[Fact] public void CalculateAliquotSumReturnsThreeForDeficientNumberFour() { Arrange.int number = 4; Act.int result = Method_id_311.CalculateAliquotSum(number); Assert.Equal(3, result); }
[Fact] public void CalculateAliquotSumReturnsSixteenForAbundantNumberTwelve() { Arrange.int number = 12; Act.int result = Method_id_311.CalculateAliquotSum(number); Assert.Equal(16, result); }
[Fact] public void CalculateAliquotSumReturnsTwentyEightForPerfectNumberTwentyEight() { Arrange.int number = 28; Act.int result = Method_id_311.CalculateAliquotSum(number); Assert.Equal(28, result); }

    }
}
