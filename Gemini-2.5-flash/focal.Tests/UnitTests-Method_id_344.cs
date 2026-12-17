using Xunit;

namespace focal.Tests
{
    public class Method_id_344Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_344.GetSum(null)); }
[Fact] public void TestEmptyStringReturnsZero() { string number = ""; int expected = 0; int actual = Method_id_344.GetSum(number); Assert.Equal(expected, actual); }
[Fact] public void TestSingleDigitOddLengthReturnsDigitValue() { string number = "5"; int expected = 5; int actual = Method_id_344.GetSum(number); Assert.Equal(expected, actual); }
[Fact] public void TestTwoDigitsEvenLengthFirstDoubledSecondNot() { string number = "12"; int expected = 4; int actual = Method_id_344.GetSum(number); Assert.Equal(expected, actual); }
[Fact] public void TestTwoDigitsEvenLengthFirstDoubledExceedsNineSecondNot() { string number = "50"; int expected = 1; int actual = Method_id_344.GetSum(number); Assert.Equal(expected, actual); }
[Fact] public void TestThreeDigitsOddLengthMixedConditions() { string number = "123"; int expected = 8; int actual = Method_id_344.GetSum(number); Assert.Equal(expected, actual); }
[Fact] public void TestThreeDigitsOddLengthFirstNotDoubledSecondDoubledExceedsNineThirdNot() { string number = "167"; int expected = 11; int actual = Method_id_344.GetSum(number); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithAllZerosReturnsZero() { string number = "0000"; int expected = 0; int actual = Method_id_344.GetSum(number); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithOnlyDigitsRequiringDoublingAndSubtractingNine() { string number = "56789"; int expected = 31; int actual = Method_id_344.GetSum(number); Assert.Equal(expected, actual); }
[Fact] public void TestLongStringAllConditionsCovered() { string number = "123456789"; int expected = 47; int actual = Method_id_344.GetSum(number); Assert.Equal(expected, actual); }

    }
}
