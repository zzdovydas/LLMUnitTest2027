using Xunit;

namespace focal.Tests
{
    public class Method_id_344Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsZero() { var number = ""; var result = Method_id_344.GetSum(number); Assert.Equal(0, result); }
[Fact] public void TestSingleDigitNotDoubledReturnsDigit() { var number = "5"; var result = Method_id_344.GetSum(number); Assert.Equal(5, result); }
[Fact] public void TestSingleZeroReturnsZero() { var number = "0"; var result = Method_id_344.GetSum(number); Assert.Equal(0, result); }
[Fact] public void TestTwoDigitsFirstDoubledWithoutReduction() { var number = "12"; var result = Method_id_344.GetSum(number); Assert.Equal(4, result); }
[Fact] public void TestTwoDigitsDoubledGreaterThanNineIsReduced() { var number = "59"; var result = Method_id_344.GetSum(number); Assert.Equal(10, result); }
[Fact] public void TestTwoDigitsNineNineReturnsEighteen() { var number = "99"; var result = Method_id_344.GetSum(number); Assert.Equal(18, result); }
[Fact] public void TestLuhnExampleNumberReturnsSeventy() { var number = "79927398713"; var result = Method_id_344.GetSum(number); Assert.Equal(70, result); }
[Fact] public void TestAllZerosReturnsZero() { var number = "0000"; var result = Method_id_344.GetSum(number); Assert.Equal(0, result); }

    }
}
